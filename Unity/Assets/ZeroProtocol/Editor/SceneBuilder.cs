using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
namespace ZeroProtocol.Editor {
    public static class SceneBuilder {
        const string Root="Assets/ZeroProtocol", Gen=Root+"/Generated", ScenePath=Gen+"/Scenes/R07.unity";
        static readonly Dictionary<string,Material> Mats=new Dictionary<string,Material>();
        static readonly List<string> Missing=new List<string>();
        static bool strict;
        [MenuItem("Zero Protocol/1. Generate prototype (fallback allowed)")]
        public static void BuildPrototype(){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())Build(false);}
        [MenuItem("Zero Protocol/2. Generate final candidate (FBX required)")]
        public static void BuildFinal(){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())Build(true);}
        public static void BuildBatch(){Build(Environment.GetCommandLineArgs().Contains("-zpStrict"));}
        [MenuItem("Zero Protocol/3. Build Windows game")]
        public static void BuildWindows(){
            const string releaseScene="Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity";if(!File.Exists(releaseScene))throw new Exception("Generate polished scene first.");
            Directory.CreateDirectory("Builds/ZeroProtocol");
            var report=BuildPipeline.BuildPlayer(new[]{releaseScene},"Builds/ZeroProtocol/ZeroProtocol.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build: "+report.summary.result);
        }
        static readonly string[] Models={"Console","Locker","DeskLamp","PowerCabinet","ServerRack","CoolingFan","CoolingUnit","ExperimentTable","ContainmentPod","CardReader","AlarmLamp","ToolCart","WallModule","FloorModule","CeilingModule","DoorModule","PressurePlate","Keycard","Sign"};
        static void Build(bool requireFBX){
            if(GraphicsSettings.currentRenderPipeline!=null)throw new Exception("Baseline requires a Built-in Render Pipeline project. Convert shaders deliberately in polish stage.");
            strict=requireFBX;Missing.Clear();Mats.Clear();
            if(strict){var absent=Models.Where(m=>!AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath(m))).ToArray();if(absent.Length>0)throw new Exception("Missing FBX: "+string.Join(", ",absent));}
            foreach(string s in new[]{Gen,Gen+"/Scenes",Gen+"/Materials",Gen+"/Prefabs"})Directory.CreateDirectory(s);AssetDatabase.Refresh();
            EnsureTag("ToolCart");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.24f,.29f,.33f);RenderSettings.fog=false;
            Mat("M_Metal","T03_Metal",Color.white,.35f,.45f);Mat("M_Dark",null,new Color(.085f,.12f,.15f),.2f,.35f);
            Mat("M_Light",null,new Color(.20f,.78f,.71f),.15f,.4f);Mat("M_Hazard","T06_Hazard",Color.white,.2f,.25f);
            Mat("M_Server","T04_Server",Color.white,.25f,.35f);Mat("M_Terminal","T05_Terminal",Color.white,.1f,.45f,true);
            Mat("M_Sign","T07_Sign",Color.white,0,.2f);Mat("M_Floor","T01_Floor",Color.white,.15f,.25f);Mat("M_Wall","T02_Wall",Color.white,.1f,.28f);Mat("M_Keycard","T08_Keycard",Color.white,0,.2f);
            var world=new GameObject("R07_World").transform;var structure=new GameObject("Architecture").transform;structure.SetParent(world);
            for(int x=0;x<10;x++)for(int z=0;z<8;z++){
                var p=new Vector3(-9+2*x,0,-7+2*z);var floorTile=Model("FloorModule",p,0,new Vector3(2,.15f,2),"M_Floor",structure);AddBoundsCollider(floorTile);
                Model("CeilingModule",p+Vector3.up*3.2f,0,new Vector3(2,.15f,2),"M_Wall",structure);
            }
            Wall(-10,8,-5.9f,8,structure);Wall(-4.1f,8,10,8,structure);Cube("ObservationLintel",new Vector3(-5,2.85f,8),new Vector3(1.8f,.7f,.18f),Mats["M_Metal"],structure,true);Wall(-10,-8,10,-8,structure);Wall(-10,-8,-10,8,structure);Wall(10,-8,10,-.85f,structure);Wall(10,.85f,10,8,structure);
            foreach(float z in new[]{-1.4f,1.4f}){Wall(-10,z,-5.85f,z,structure);Wall(-4.15f,z,4.15f,z,structure);Wall(5.85f,z,10,z,structure);foreach(float x in new[]{-5f,5f})Cube("DoorLintel",new Vector3(x,2.825f,z),new Vector3(1.7f,.75f,.18f),Mats["M_Metal"],structure,true);}
            Wall(0,1.4f,0,8,structure);Wall(0,-8,0,-1.4f,structure);
            Cube("ExitLintel",new Vector3(10,2.825f,0),new Vector3(.18f,.75f,1.7f),Mats["M_Metal"],structure,true);
            var devices=new GameObject("Devices").transform;devices.SetParent(world);
            var session=new GameObject("GameSession").AddComponent<GameSession>();session.gameObject.AddComponent<GameHUD>();session.audioSource=session.gameObject.AddComponent<AudioSource>();session.audioSource.playOnAwake=false;session.audioSource.spatialBlend=0;
            session.click=Audio("Interact");session.success=Audio("Success");session.error=Audio("Error");
            var main=new List<Light>();var emergency=new List<Light>();
            // Real instantiated prefab with a reusable, initially-red point light.
            GameObject lampSource=Model("AlarmLamp",Vector3.zero,0,new Vector3(.36f,.42f,.36f),"M_Hazard",null);
            Point("EmergencyLight",new Vector3(0,.42f,0),new Color(1,.12f,.07f),1.8f,8,lampSource.transform);
            GameObject lampPrefab=PrefabUtility.SaveAsPrefabAsset(lampSource,Gen+"/Prefabs/EmergencyLamp.prefab");UnityEngine.Object.DestroyImmediate(lampSource);
            foreach(var p in new[]{new Vector3(-5,2.85f,4.6f),new Vector3(5,2.85f,4.6f),new Vector3(-5,2.85f,-4.6f),new Vector3(5,2.85f,-4.6f),new Vector3(0,2.85f,0)}){
                main.Add(Point("MainLight",p,new Color(.74f,.9f,1),2.6f,10,world));
                var inst=(GameObject)PrefabUtility.InstantiatePrefab(lampPrefab);inst.transform.SetParent(world);inst.transform.position=p+new Vector3(.5f,-.65f,0);emergency.Add(inst.GetComponentInChildren<Light>());
            }
            session.mainLights=main.ToArray();session.emergencyLights=emergency.ToArray();
            // Control room. All console interaction faces the corridor / -Z.
            var console=Device("Console",-7.5f,5.8f,new Vector3(2.2f,1.78f,.9f),"M_Metal",devices);FallbackDetail(console,"Display",new Vector3(0,1.45f,-.46f),new Vector3(1.34f,.54f,.035f),"M_Terminal");Action(console,DeviceAction.ActionType.Terminal,"Access terminal");
            var locker=Model("Locker",new Vector3(-2.5f,0,6.9f),0,new Vector3(1.4f,1.7f,.60f),"M_Metal",devices);
            var drawer=FindChild(locker.transform,"DrawerPivot");if(!drawer){if(strict)throw new Exception("Locker missing DrawerPivot");drawer=BuildPrototypeDrawer(locker);}else foreach(var renderer in locker.GetComponentsInChildren<Renderer>())AddBoundsCollider(renderer.gameObject);
            var tray=FindChild(drawer,"DrawerBottom");var trayRenderer=tray?tray.GetComponent<Renderer>():null;
            Vector3 fusePosition=trayRenderer?new Vector3(trayRenderer.bounds.center.x,trayRenderer.bounds.max.y+.06f,trayRenderer.bounds.center.z):drawer.position+new Vector3(0,.10f,0);
            var fuse=Cube("SpareFuse",fusePosition,new Vector3(.23f,.12f,.12f),Mats["M_Light"],drawer,true);var pi=fuse.AddComponent<PickupItem>();pi.itemId="FUSE";pi.prompt="Take spare fuse";
            var dr=locker.AddComponent<DrawerController>();dr.prompt="Open locker";dr.drawer=drawer;dr.contents=fuse;dr.localTravel=drawer.parent.InverseTransformVector(-locker.transform.forward*.45f);fuse.SetActive(false);
            var lamp=Device("DeskLamp",-8.2f,3f,new Vector3(.56f,.90f,.56f),"M_Dark",devices);var ls=lamp.AddComponent<LampSwitch>();ls.lamp=Point("DeskLampLight",lamp.transform.position+Vector3.up*.92f,new Color(1,.84f,.60f),3,4,lamp.transform);
            var note1=Note("MaintenanceNoteA",new Vector3(-6.1f,1.15f,5.18f),"Maintenance note A: FIRST TWO DIGITS = 73",devices);
            // Energy room
            var power=Device("PowerCabinet",-8,-5.3f,new Vector3(1.2f,1.7f,.66f),"M_Metal",devices);FallbackDetail(power,"Warning",new Vector3(0,1.35f,-.35f),new Vector3(.78f,.20f,.03f),"M_Hazard");Action(power,DeviceAction.ActionType.Power,"Repair power grid");
            var server=Device("ServerRack",-3,-6.5f,new Vector3(1.45f,2.05f,.82f),"M_Dark",devices);FallbackDetail(server,"ServerFront",new Vector3(0,1.03f,-.43f),new Vector3(1.3f,1.9f,.04f),"M_Server");Action(server,DeviceAction.ActionType.Info,"Inspect server", "Server log: maintenance note B is beside this rack.");
            Note("MaintenanceNoteB",new Vector3(-1.7f,1.15f,-6),"Maintenance note B: LAST TWO DIGITS = 19",devices);
            // Core laboratory
            var fan=Device("CoolingFan",2.5f,5.8f,new Vector3(1.5f,1.35f,.65f),"M_Metal",devices);var rotor=FindChild(fan.transform,"RotorPivot");
            if(!rotor){if(strict)throw new Exception("CoolingFan missing RotorPivot");rotor=new GameObject("RotorPivot").transform;rotor.SetParent(fan.transform);rotor.localPosition=new Vector3(0,.73f,-.39f);for(int i=0;i<5;i++){var b=Cube("Blade_"+i,rotor.position+Quaternion.Euler(0,0,i*72)*new Vector3(0,.27f,0),new Vector3(.12f,.46f,.07f),Mats["M_Dark"],rotor,false);b.transform.rotation=Quaternion.Euler(0,0,i*72);}}
            var fm=fan.AddComponent<FanMotor>();fm.rotor=rotor;fm.localAxis=rotor.InverseTransformDirection(fan.transform.forward).normalized;fm.prompt="Toggle ventilation fan";
            var cooling=Device("CoolingUnit",7.1f,5.9f,new Vector3(1.4f,1.8f,.8f),"M_Metal",devices);var cf=cooling.AddComponent<CoolingFeedback>();cf.prompt="Toggle coolant flow";cf.status=Point("CoolantStatus",cooling.transform.position+new Vector3(0,1.05f,-.55f),Color.red,1.4f,2,cooling.transform);cf.steam=Steam(cooling.transform.position+Vector3.up*1.85f,cooling.transform);
            var table=Device("ExperimentTable",8,3.2f,new Vector3(1.8f,.94f,.78f),"M_Metal",devices);
            var key=Model("Keycard",new Vector3(8,.99f,2.83f),0,new Vector3(.16f,.01f,.10f),"M_Keycard",devices);AddBoundsCollider(key,.06f);var kp=key.AddComponent<PickupItem>();kp.itemId="KEYCARD";kp.prompt="Collect access card";
            // A flat pickup is hard to aim at; a glowing small holder stands beside it.
            var keyGlow=Point("CardLocator",new Vector3(8,1.10f,2.83f),Color.cyan,.85f,1.6f,key.transform);
            var pod=Device("ContainmentPod",5.5f,3.1f,new Vector3(1.4f,2.06f,1.4f),"M_Metal",devices);Action(pod,DeviceAction.ActionType.Info,"Inspect containment pod","Containment log: incident evidence was moved to the archive wing beyond Observation.");
            BuildObservationWing(world,structure,devices);
            // Safety room: dynamic cart, collision bumper and physical plate.
            var cart=Device("ToolCart",4,-5.2f,new Vector3(1.0f,1.05f,.75f),"M_Metal",devices);cart.tag="ToolCart";var rb=cart.AddComponent<Rigidbody>();rb.mass=12;rb.linearDamping=2;rb.angularDamping=8;rb.constraints=RigidbodyConstraints.FreezeRotation;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            PrototypeEquipment(cart,true);
            Action(cart,DeviceAction.ActionType.Info,"Push tool cart toward pressure bumper","Walk into the cart to push it east into the illuminated pressure bumper.");
            var plate=Model("PressurePlate",new Vector3(6.6f,.001f,-5.2f),0,new Vector3(1.5f,.11f,1.5f),"M_Hazard",devices); // visual plate only; bumper provides real collision
            var bumper=Cube("PressureBumper",new Vector3(7.35f,.23f,-5.2f),new Vector3(.18f,.46f,1.5f),Mats["M_Hazard"],devices,true);var sensor=bumper.AddComponent<PressureSensor>();sensor.signal=Point("PressureSignal",new Vector3(7.35f,.60f,-5.2f),Color.red,2.2f,3,bumper.transform);
            var reader=Device("CardReader",8.5f,-2.4f,new Vector3(.5f,1.5f,.4f),"M_Dark",devices);PrototypeEquipment(reader,false);Action(reader,DeviceAction.ActionType.Card,"Use keycard reader");
            var bypass=Cube("EmergencyBypass",new Vector3(9.4f,1.05f,-3.9f),new Vector3(.42f,.7f,.55f),Mats["M_Hazard"],devices,true);Action(bypass,DeviceAction.ActionType.Bypass,"Emergency bypass");
            // Exit is a moving panel; collider travels with it. Finish at a separate terminal.
            var door=Model("DoorModule",new Vector3(10,0,0),90,new Vector3(1.7f,2.45f,.16f),"M_Metal",structure);AddBoundsCollider(door);var ed=door.AddComponent<ExitDoor>();ed.panel=door.transform;
            var exitTerm=Cube("ExitTerminal",new Vector3(9.65f,1.10f,1.08f),new Vector3(.30f,.65f,.35f),Mats["M_Terminal"],devices,true);var et=exitTerm.AddComponent<EscapeTerminal>();et.exit=ed;et.prompt="Unlock / evacuate";
            Cube("ExitLanding",new Vector3(10.85f,-.075f,0),new Vector3(1.7f,.15f,1.7f),Mats["M_Floor"],structure,true);
            var zone=new GameObject("EscapeZone");zone.transform.position=new Vector3(10.85f,1,0);var trigger=zone.AddComponent<BoxCollider>();trigger.size=new Vector3(1.25f,2,1.6f);trigger.isTrigger=true;zone.AddComponent<EscapeZone>().door=ed;
            Cube("LandingBarrier",new Vector3(11.68f,1,0),new Vector3(.12f,2,1.7f),Mats["M_Metal"],structure,true);
            foreach(float z in new[]{-.86f,.86f})Cube("LandingSide",new Vector3(10.85f,1,z),new Vector3(1.7f,2,.12f),Mats["M_Metal"],structure,true);
            Model("Sign",new Vector3(-9.8f,1.45f,4.6f),90,new Vector3(.65f,.65f,.02f),"M_Sign",world);
            // Extra guide signs are physical in-world UI, not external images.
            foreach(var item in new[]{new {Label="CONTROL",Pos=new Vector3(-5,2.55f,1.22f),Yaw=180f},new {Label="CORE LAB",Pos=new Vector3(5,2.55f,1.22f),Yaw=180f},new {Label="ENERGY",Pos=new Vector3(-5,2.55f,-1.22f),Yaw=0f},new {Label="SECURITY",Pos=new Vector3(5,2.55f,-1.22f),Yaw=0f}})WorldText(item.Label,item.Pos,item.Yaw,world);
            // Player with Rigidbody and CapsuleCollider; footsteps can be added after gating.
            var player=new GameObject("Player");player.transform.position=new Vector3(-5,0.05f,11);player.transform.rotation=Quaternion.Euler(0,180,0);var cap=player.AddComponent<CapsuleCollider>();cap.height=1.8f;cap.radius=.32f;cap.center=new Vector3(0,.9f,0);
            var body=player.AddComponent<Rigidbody>();body.mass=75;body.freezeRotation=true;body.interpolation=RigidbodyInterpolation.Interpolate;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            var camera=new GameObject("PlayerCamera");camera.tag="MainCamera";camera.transform.SetParent(player.transform,false);camera.transform.localPosition=new Vector3(0,1.62f,0);var cam=camera.AddComponent<Camera>();cam.nearClipPlane=.05f;cam.fieldOfView=75;camera.AddComponent<AudioListener>();
            var flashlight=new GameObject("Flashlight");flashlight.transform.SetParent(camera.transform,false);var fl=flashlight.AddComponent<Light>();fl.type=LightType.Spot;fl.intensity=3;fl.range=14;fl.spotAngle=65;fl.enabled=true;
            var controller=player.AddComponent<PlayerController>();controller.view=cam;controller.flashlight=fl;
            session.gameObject.AddComponent<IntroSequence>().view=cam;
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene,ScenePath);
            // Do not silently erase the user's other build scenes.
            var existing=EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath).ToList();existing.Insert(0,new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=existing.ToArray();
            AssetDatabase.SaveAssets();File.WriteAllText(Gen+"/generation_status.txt",(strict?"STRICT_CANDIDATE":"PROTOTYPE")+"\nFallbacks: "+(Missing.Count==0?"none":string.Join(", ",Missing.Distinct()))+"\nRequires manual Play-mode validation.\n");AssetDatabase.Refresh();
            Debug.Log("Zero Protocol scene generated. Mode="+(strict?"strict candidate":"prototype")+"; fallback model count="+Missing.Distinct().Count());
        }
        // S0 stand-in only: hollow cabinet and an actual tray; final assets still require Max/FBX.
        static Transform BuildPrototypeDrawer(GameObject locker){
            var fallback=locker.transform.Find("FALLBACK_Locker");
            if(fallback)UnityEngine.Object.DestroyImmediate(fallback.gameObject);
            var origin=locker.transform.position;
            Cube("CabinetLeft",origin+new Vector3(-.66f,.85f,0),new Vector3(.08f,1.7f,.6f),Mats["M_Metal"],locker.transform,true);
            Cube("CabinetRight",origin+new Vector3(.66f,.85f,0),new Vector3(.08f,1.7f,.6f),Mats["M_Metal"],locker.transform,true);
            Cube("CabinetBack",origin+new Vector3(0,.85f,.27f),new Vector3(1.24f,1.7f,.06f),Mats["M_Dark"],locker.transform,true);
            Cube("CabinetTop",origin+new Vector3(0,1.66f,0),new Vector3(1.4f,.08f,.6f),Mats["M_Metal"],locker.transform,true);
            Cube("CabinetBase",origin+new Vector3(0,.41f,0),new Vector3(1.24f,.82f,.6f),Mats["M_Metal"],locker.transform,true);
            var pivot=new GameObject("DrawerPivot").transform;pivot.SetParent(locker.transform,false);pivot.localPosition=new Vector3(0,.94f,0);
            Cube("DrawerBottom",pivot.position,new Vector3(1.16f,.05f,.48f),Mats["M_Dark"],pivot,true);
            Cube("DrawerFront",pivot.position+new Vector3(0,.10f,-.27f),new Vector3(1.22f,.25f,.06f),Mats["M_Metal"],pivot,true);
            Cube("DrawerBack",pivot.position+new Vector3(0,.08f,.22f),new Vector3(1.16f,.16f,.04f),Mats["M_Dark"],pivot,true);
            foreach(float x in new[]{-.56f,.56f})Cube("DrawerSide",pivot.position+new Vector3(x,.08f,0),new Vector3(.04f,.16f,.48f),Mats["M_Dark"],pivot,true);
            foreach(float x in new[]{-.22f,.22f})Cube("HandleMount",pivot.position+new Vector3(x,.10f,-.33f),new Vector3(.05f,.05f,.10f),Mats["M_Light"],pivot,false);
            Cube("DrawerHandle",pivot.position+new Vector3(0,.10f,-.39f),new Vector3(.49f,.055f,.055f),Mats["M_Light"],pivot,true);
            WorldText("FUSE / PULL",origin+new Vector3(0,1.43f,-.32f),0,locker.transform);
            return pivot;
        }
        static void PrototypeEquipment(GameObject root,bool cart){
            var fallback=root.transform.Find("FALLBACK_"+root.name);if(!fallback)return;
            UnityEngine.Object.DestroyImmediate(fallback.gameObject);
            Vector3 p=root.transform.position;
            if(cart){
                foreach(float y in new[]{.28f,.79f}){
                    Cube("CartShelf",p+new Vector3(0,y,0),new Vector3(.92f,.055f,.67f),Mats["M_Metal"],root.transform,false);
                    foreach(float z in new[]{-.32f,.32f})Cube("TrayRim",p+new Vector3(0,y+.055f,z),new Vector3(.92f,.11f,.035f),Mats["M_Hazard"],root.transform,false);
                }
                foreach(float x in new[]{-.40f,.40f})foreach(float z in new[]{-.27f,.27f}){
                    Cube("CartPost",p+new Vector3(x,.56f,z),new Vector3(.045f,.61f,.045f),Mats["M_Metal"],root.transform,false);
                    var wheel=GameObject.CreatePrimitive(PrimitiveType.Cylinder);wheel.name="CartWheel";wheel.transform.SetParent(root.transform);wheel.transform.position=p+new Vector3(x,.12f,z);wheel.transform.rotation=Quaternion.Euler(90,0,0);wheel.transform.localScale=new Vector3(.24f,.045f,.24f);wheel.GetComponent<Renderer>().sharedMaterial=Mats["M_Dark"];UnityEngine.Object.DestroyImmediate(wheel.GetComponent<Collider>());
                }
                foreach(float z in new[]{-.27f,.27f})Cube("HandleUpright",p+new Vector3(-.46f,.88f,z),new Vector3(.055f,.34f,.055f),Mats["M_Light"],root.transform,false);
                Cube("PushHandle",p+new Vector3(-.46f,1.04f,0),new Vector3(.07f,.07f,.59f),Mats["M_Light"],root.transform,false);
                WorldText("TOOL CART",p+new Vector3(0,.63f,-.36f),0,root.transform);
            }else{
                Cube("ReaderBase",p+new Vector3(0,.05f,0),new Vector3(.48f,.10f,.38f),Mats["M_Metal"],root.transform,false);
                Cube("ReaderPedestal",p+new Vector3(0,.63f,0),new Vector3(.12f,1.12f,.14f),Mats["M_Metal"],root.transform,false);
                Cube("ReaderHead",p+new Vector3(0,1.28f,0),new Vector3(.48f,.44f,.24f),Mats["M_Dark"],root.transform,false);
                Cube("ReaderScreen",p+new Vector3(0,1.37f,-.125f),new Vector3(.35f,.17f,.015f),Mats["M_Terminal"],root.transform,false);
                Cube("CardSlotRim",p+new Vector3(0,1.18f,-.14f),new Vector3(.35f,.07f,.035f),Mats["M_Light"],root.transform,false);
                Cube("CardSlot",p+new Vector3(0,1.18f,-.163f),new Vector3(.29f,.023f,.012f),Mats["M_Dark"],root.transform,false);
                WorldText("KEYCARD / E",p+new Vector3(0,1.62f,-.15f),0,root.transform);
            }
        }
        static void BuildObservationWing(Transform world,Transform structure,Transform devices){
            for(int x=0;x<5;x++)for(int z=0;z<6;z++){
                var p=new Vector3(-9+2*x,0,9+2*z);var tile=Model("FloorModule",p,0,new Vector3(2,.15f,2),"M_Floor",structure);AddBoundsCollider(tile);
                Model("CeilingModule",p+Vector3.up*3.2f,0,new Vector3(2,.15f,2),"M_Wall",structure);
            }
            Wall(-10,8,-10,20,structure);Wall(0,8,0,20,structure);Wall(-10,20,0,20,structure);
            Wall(-10,14,-5.9f,14,structure);Wall(-4.1f,14,0,14,structure);
            Cube("ArchiveLintel",new Vector3(-5,2.85f,14),new Vector3(1.8f,.7f,.18f),Mats["M_Metal"],structure,true);
            var shutter=Cube("ArchivePowerShutter",new Vector3(-5,1.225f,14),new Vector3(1.8f,2.45f,.16f),Mats["M_Hazard"],devices,true);
            var gate=shutter.AddComponent<PowerGate>();gate.signal=Point("ArchiveLockSignal",new Vector3(-3.8f,2.3f,13.7f),Color.red,1.5f,3,world);
            Point("ObservationLight",new Vector3(-5,2.8f,11),new Color(.3f,.65f,.8f),1.8f,9,world);
            Point("ArchiveLight",new Vector3(-5,2.8f,17),new Color(.85f,.64f,.32f),1.8f,9,world);
            WorldText("CONTROL / POWER",new Vector3(-5,2.55f,8.15f),180,world);
            WorldText("OBSERVATION",new Vector3(-5,2.55f,7.85f),0,world);
            WorldText("INCIDENT ARCHIVE",new Vector3(-5,2.6f,13.85f),0,world);
            foreach(float x in new[]{-8.3f,-1.7f}){
                Cube("ObservationBench",new Vector3(x,.48f,10.5f),new Vector3(1.8f,.15f,.7f),Mats["M_Metal"],devices,true);
                foreach(float dx in new[]{-.65f,.65f})Cube("BenchLeg",new Vector3(x+dx,.22f,10.5f),new Vector3(.1f,.44f,.5f),Mats["M_Dark"],devices,true);
                Device("ServerRack",x,18.5f,new Vector3(1.45f,2.05f,.82f),"M_Server",devices);
            }
            Note("EvacuationOrder",new Vector3(-7,1.1f,12.3f),"Evacuation denied. Restore POWER in Energy, then return to the archive shutter behind you.",devices);
            var recorder=Device("Console",-5,18.2f,new Vector3(2.2f,1.78f,.9f),"M_Metal",devices);
            FallbackDetail(recorder,"Display",new Vector3(0,1.45f,-.46f),new Vector3(1.34f,.54f,.035f),"M_Terminal");
            var terminal=recorder.AddComponent<ArchiveTerminal>();terminal.warning=Point("EvidenceAlarm",new Vector3(-5,2.5f,17.5f),Color.red,3,6,world);terminal.warning.enabled=false;
            terminal.alarm=recorder.AddComponent<AudioSource>();terminal.alarm.clip=Audio("Alarm");terminal.alarm.playOnAwake=false;terminal.alarm.spatialBlend=1;terminal.alarm.volume=.35f;
            WorldText("RECOVER INCIDENT 07",new Vector3(-5,2.25f,18),0,world);
        }
        static string ModelPath(string n)=>Root+"/Models/"+n+".fbx";
        static AudioClip Audio(string n)=>AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/"+n+".wav");
        static void EnsureTag(string tag){var o=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);var a=o.FindProperty("tags");for(int i=0;i<a.arraySize;i++)if(a.GetArrayElementAtIndex(i).stringValue==tag)return;a.InsertArrayElementAtIndex(a.arraySize);a.GetArrayElementAtIndex(a.arraySize-1).stringValue=tag;o.ApplyModifiedProperties();}
        static Material Mat(string name,string tex,Color c,float metal,float smooth,bool emissive=false){string path=Gen+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(m,path);}m.color=c;m.SetFloat("_Metallic",metal);m.SetFloat("_Glossiness",smooth);if(tex!=null){var t=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/Textures/"+tex+".png");if(!t)throw new Exception("Texture missing: "+tex);m.mainTexture=t;if(emissive){m.EnableKeyword("_EMISSION");m.SetTexture("_EmissionMap",t);m.SetColor("_EmissionColor",Color.white*.7f);}}EditorUtility.SetDirty(m);Mats[name]=m;return m;}
        static GameObject Cube(string n,Vector3 p,Vector3 scale,Material m,Transform parent,bool coll){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(parent);o.transform.position=p;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=m;if(!coll)UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());return o;}
        static GameObject Model(string n,Vector3 pos,float yaw,Vector3 expected,string material,Transform parent){
            var go=new GameObject(n);go.transform.SetParent(parent);go.transform.position=pos;
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath(n));if(asset){var child=(GameObject)PrefabUtility.InstantiatePrefab(asset);child.transform.SetParent(go.transform,false);child.transform.localPosition=Vector3.zero;
                // Preserve imported Z-up conversion; this Max pack's front maps to +Z, gameplay faces -Z.
                child.transform.localRotation=Quaternion.Euler(0,180,0)*child.transform.localRotation;
                foreach(var r in child.GetComponentsInChildren<Renderer>()){var old=r.sharedMaterials;for(int i=0;i<old.Length;i++){string nm=old[i]?old[i].name:"";var matched=Mats.FirstOrDefault(kv=>nm.IndexOf(kv.Key,StringComparison.OrdinalIgnoreCase)>=0);old[i]=matched.Value?matched.Value:Mats[material];}r.sharedMaterials=old;}
                foreach(var collider in child.GetComponentsInChildren<Collider>())UnityEngine.Object.DestroyImmediate(collider);
                Bounds b=LocalBounds(go);if(b.size.x<.0001f||b.size.y<.0001f||b.size.z<.0001f)throw new Exception("FBX has empty bounds: "+n);
                // Uniform fit by primary height, then verify proportions; never quietly non-uniformly squash devices.
                float factor=expected.y/b.size.y;child.transform.localScale*=factor;b=LocalBounds(go);
                if(Mathf.Abs(b.size.x-expected.x)>expected.x*.35f||Mathf.Abs(b.size.z-expected.z)>expected.z*.35f){string issue="Check FBX axes/proportions: "+n+" bounds "+b.size;if(strict)throw new Exception(issue);Debug.LogWarning(issue);}
                float baseY=n=="FloorModule"?-b.max.y:-b.min.y;child.transform.localPosition+=new Vector3(-b.center.x,baseY,-b.center.z);
            }else{if(strict)throw new Exception("Missing "+n);Missing.Add(n);float cy=n=="FloorModule"?-expected.y/2:expected.y/2;Cube("FALLBACK_"+n,pos+Vector3.up*cy,expected,Mats[material],go.transform,false);}
            go.transform.rotation=Quaternion.Euler(0,yaw,0);return go;
        }
        static Bounds LocalBounds(GameObject go){var rs=go.GetComponentsInChildren<Renderer>();if(rs.Length==0)return new Bounds(Vector3.zero,Vector3.zero);bool first=true;Bounds result=new Bounds();foreach(var r in rs){var b=r.bounds;for(int i=0;i<8;i++){Vector3 c=b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));Vector3 p=go.transform.InverseTransformPoint(c);if(first){result=new Bounds(p,Vector3.zero);first=false;}else result.Encapsulate(p);}}return result;}
        static void AddBoundsCollider(GameObject go,float min=0){var b=LocalBounds(go);var c=go.AddComponent<BoxCollider>();c.center=b.center;c.size=new Vector3(Mathf.Max(min,b.size.x),Mathf.Max(min,b.size.y),Mathf.Max(min,b.size.z));}
        static GameObject Device(string n,float x,float z,Vector3 dimensions,string m,Transform parent){var o=Model(n,new Vector3(x,0,z),0,dimensions,m,parent);AddBoundsCollider(o);return o;}
        static void Wall(float x1,float z1,float x2,float z2,Transform parent){float len=Vector2.Distance(new Vector2(x1,z1),new Vector2(x2,z2));float yaw=Mathf.Atan2(-(z2-z1),x2-x1)*Mathf.Rad2Deg;var o=Model("WallModule",new Vector3((x1+x2)/2,0,(z1+z2)/2),yaw,new Vector3(2,3.2f,.18f),"M_Wall",parent);o.transform.localScale=new Vector3(len/2,1,1);AddBoundsCollider(o);}
        static Transform FindChild(Transform t,string n){return t.GetComponentsInChildren<Transform>(true).FirstOrDefault(x=>x.name==n||x.name.EndsWith("_"+n));}
        static void FallbackDetail(GameObject o,string n,Vector3 local,Vector3 size,string m){if(!o.transform.Find("FALLBACK_"+o.name))return;Cube(n,o.transform.position+local,size,Mats[m],o.transform,false);}
        static DeviceAction Action(GameObject o,DeviceAction.ActionType t,string prompt,string text=""){var a=o.AddComponent<DeviceAction>();a.action=t;a.prompt=prompt;a.text=text;return a;}
        static GameObject Note(string name,Vector3 p,string text,Transform parent){var o=Cube(name,p,new Vector3(.35f,.25f,.15f),Mats["M_Sign"],parent,true);Cube(name+"_Stand",new Vector3(p.x,(p.y-.125f)/2,p.z),new Vector3(.10f,p.y-.125f,.10f),Mats["M_Metal"],parent,true);Action(o,DeviceAction.ActionType.Note,"Read maintenance note",text);return o;}
        static Light Point(string n,Vector3 p,Color c,float intensity,float range,Transform parent){var o=new GameObject(n);o.transform.SetParent(parent);o.transform.position=p;var l=o.AddComponent<Light>();l.type=LightType.Point;l.color=c;l.intensity=intensity;l.range=range;l.shadows=LightShadows.Soft;return l;}
        static ParticleSystem Steam(Vector3 p,Transform parent){var o=new GameObject("CoolantMist");o.transform.SetParent(parent);o.transform.position=p;var ps=o.AddComponent<ParticleSystem>();var main=ps.main;main.playOnAwake=false;main.loop=true;main.startLifetime=1.7f;main.startSpeed=.8f;main.startSize=new ParticleSystem.MinMaxCurve(.08f,.23f);main.startColor=new Color(.55f,.9f,1,.35f);main.simulationSpace=ParticleSystemSimulationSpace.World;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=14;shape.radius=.1f;o.transform.rotation=Quaternion.Euler(-90,0,0);var em=ps.emission;em.rateOverTime=32;var renderer=o.GetComponent<ParticleSystemRenderer>();var shader=Shader.Find("Particles/Standard Unlit");if(shader){var path=Gen+"/Materials/M_Mist.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}renderer.sharedMaterial=mat;}ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);return ps;}
        static void WorldText(string text,Vector3 p,float yaw,Transform parent){var o=new GameObject("Sign_"+text);o.transform.SetParent(parent);o.transform.position=p;o.transform.rotation=Quaternion.Euler(0,yaw,0);var t=o.AddComponent<TextMesh>();t.text=text;t.characterSize=.065f;t.fontSize=42;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.color=new Color(.35f,.92f,.86f);var renderer=o.GetComponent<Renderer>();string path=Gen+"/Materials/M_WorldText.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(!mat){mat=new Material(renderer.sharedMaterial);mat.shader=Shader.Find("ZeroProtocol/WorldText");AssetDatabase.CreateAsset(mat,path);}renderer.sharedMaterial=mat;}
    }
}
