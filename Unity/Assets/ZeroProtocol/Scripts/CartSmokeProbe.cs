#if UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;
namespace ZeroProtocol {
    public sealed class CartContactWitness:MonoBehaviour {
        public bool player,cart;
        void OnCollisionEnter(Collision c){if(c.rigidbody){if(c.rigidbody.GetComponent<PlayerController>())player=true;if(c.rigidbody.CompareTag("ToolCart"))cart=true;}}
    }
    public sealed class CartSmokeProbe:MonoBehaviour {
        bool failed;
        bool Check(bool ok,string label){if(ok)Debug.Log("CART_CHECK_PASS: "+label);else {failed=true;Debug.LogError("CART_CHECK_FAIL: "+label);}return ok;}
        IEnumerator Start(){
            yield return new WaitForSecondsRealtime(1);
            var g=GameSession.Instance;var cart=FindFirstObjectByType<CartRecovery>();var rb=cart.GetComponent<Rigidbody>();var p=FindFirstObjectByType<PlayerController>();var playerBody=p.GetComponent<Rigidbody>();
            var sensor=FindFirstObjectByType<PressureSensor>();var witness=sensor.gameObject.AddComponent<CartContactWitness>();g.StartMission();g.SetModal("Pause");
            var originalPlayer=p.transform.position;
            rb.position=cart.Home+Vector3.left;rb.transform.position=rb.position;rb.linearVelocity=Vector3.one;
            Check(cart.TryReset(g),"displaced cart resets");
            Check(Vector3.Distance(rb.position,cart.Home)<.001f&&rb.linearVelocity==Vector3.zero,"home and velocity restored");
            Check(!g.Pressure,"reset does not set pressure");
            p.RestorePose(cart.Home,Vector3.zero,0,true);
            rb.position=cart.Home+Vector3.left*2;rb.transform.position=rb.position;
            Check(!cart.TryReset(g),"occupied bay refuses reset");
            Check(!g.Pressure,"blocked reset does not set pressure");
            p.RestorePose(originalPlayer,Vector3.zero,0,true);Check(cart.TryReset(g),"cleared bay permits reset");
            g.SetModal("");Check(!cart.TryReset(g),"reset only available while paused");
            // Drive the real player rigidbody into the actual sensor; no direct callback invocation.
            p.enabled=false;p.RestorePose(new Vector3(6.6f,.02f,-5.2f),Vector3.zero,0,true);
            for(int i=0;i<45;i++){playerBody.linearVelocity=new Vector3(3,playerBody.linearVelocity.y,0);yield return new WaitForFixedUpdate();}
            Check(witness.player&&!g.Pressure,"recorded real player contact cannot latch sensor");
            p.RestorePose(originalPlayer,Vector3.zero,0,true);p.enabled=true;
            rb.position=new Vector3(6,.02f,-5.2f);rb.transform.position=rb.position;
            for(int i=0;i<75&&!g.Pressure;i++){rb.linearVelocity=new Vector3(3,rb.linearVelocity.y,0);yield return new WaitForFixedUpdate();}
            Check(witness.cart&&g.Pressure&&sensor.signal.color==Color.green,"recorded real cart collision latches pressure and green light");
            g.SetModal("Pause");Check(cart.TryReset(g),"latched cart can return home");Check(g.Pressure,"reset preserves already latched interlock");
            Debug.Log(failed?"CART_SMOKE_FAIL":"CART_SMOKE_PASS: real physics contacts with scripted motion; not manual player push test.");UnityEditor.EditorApplication.Exit(failed?2:0);
        }
    }
}
#endif
