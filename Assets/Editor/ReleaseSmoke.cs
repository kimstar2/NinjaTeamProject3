using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon.Razer;
using UnityEngine.UI;
using _Members.KDH.Scripts.UI;
using _Members.KDH.Scripts.Object;
using Systems.Tutorial;
using Cysharp.Threading.Tasks;
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using _TevLib.SoundSystem.Runtime;
using _TevLib.ServiceLocatorSystem.PoolService;
using _TevLib.Extension.Particle;
using _TevLib.Extension.Feedbacks;
using _TevLib.FeedbackSystem.Feedbacks;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.NKY.Scripts.Enemy.Attack;
using _Members.PJH._01.Script;
using _Members.PJH._01.Script.Skill;
using _Members.JJW._01.Code;
using UnityEngine.Rendering.Universal;
using _TevLib.ServiceLocatorSystem.AudioService;
using UnityEditor.SceneManagement;
using System.Reflection;
using _Members.KDH.Scripts.Map;
using _Members.NKY.Scripts.Enemy;
using _Members.KJY._01.Scripts.Player;
using Object = UnityEngine.Object;

static class ReleaseSmoke
{
    const string Root = "Assets/_Members/";
    const string K = Root+"KJY/";
    const string Data = K+"00.GameModule/Datas/";
    const string N = Root+"NKY/Prefab/";
    const string P = Root+"PJH/03.Prefab/";
    const string J = Root+"JJW/02.Prefab/Skills/";
    const string Log = "Library/NextFlow2.txt";
    static void Line(string msg) => File.AppendAllText(Log,msg+"\n");

    [InitializeOnLoadMethod]
    static void Queue()
    {
        if(!File.Exists(Log)) EditorApplication.delayCall += Run;
    }

    static T Load<T>(string path) where T:Object
    {
        var obj = AssetDatabase.LoadAssetAtPath<T>(path);
        if(!obj) throw new Exception("missing "+path);
        return obj;
    }


    static void Check(bool ok,string msg)
    {
        if(!ok) throw new Exception(msg);
        Line("PASS "+msg);
    }

    static double expiry;
    static bool started;
    static void Run()
    {
        if(File.Exists(Log)) return;
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(scene.name!="KDH" || scene.isDirty || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || UnityEngine.SceneManagement.SceneManager.sceneCount!=1)
        {
            Line("SKIP "+scene.name+" "+scene.isDirty+" "+EditorApplication.isPlayingOrWillChangePlaymode);
            return;
        }
        Line("Start KDH play test");
        expiry=EditorApplication.timeSinceStartup+105;
        EditorApplication.update+=Watch;
        EditorApplication.playModeStateChanged+=Mode;
        Application.logMessageReceived+=OnLog;
        EditorApplication.EnterPlaymode();
    }
    static void OnLog(string msg,string trace,LogType t)
    {
        if(t==LogType.Error || t==LogType.Exception || msg.Contains("DOTWEEN") || msg.Contains("Missing") || msg.Contains("실패")) Line(t+" "+msg+" "+trace.Substring(0,Math.Min(trace.Length,400)));
    }
    static void Mode(PlayModeStateChange mode)
    {
        Line(mode+" "+UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        if(mode==PlayModeStateChange.EnteredEditMode)
        {
            EditorApplication.playModeStateChanged-=Mode;
            EditorApplication.update-=Watch;
            Application.logMessageReceived-=OnLog;
        }
    }
    static void Stop()
    {
        EditorApplication.update-=Watch;
        if(EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
    static void Watch()
    {
        if(EditorApplication.timeSinceStartup>expiry) {Line("TIMEOUT");Stop();return;}
        if(!EditorApplication.isPlaying || started || !Application.isPlaying || Time.frameCount<5) return;
        var pc=Object.FindFirstObjectByType<PlayerController>();
        if(pc==null || !pc.isActiveAndEnabled) return;
        started=true;
        pc.StartCoroutine(WithChecks(pc));
    }
    static System.Collections.IEnumerator WithChecks(PlayerController pc)
    {
        var iter=Smoke(pc);
        while(true)
        {
            try { if(!iter.MoveNext()) break; }
            catch(Exception ex){Line("FAIL "+ex);break;}
            yield return iter.Current;
        }
        Stop();
    }
    static T Read<T>(object o,string k)=>(T)o.GetType().GetField(k,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(o);
    static EnemyDataSo DataOf(string id)=>Load<EnemyDataSo>(Root+"NKY/So/Enemy/"+id+".asset");
    static void Acquire(PlayerController pc,string id)
    {
        var pool=_TevLib.ServiceLocatorSystem.ServiceLocator.GetService<IPoolingService>();
        var soul=(_Members.NKY.Scripts.Enemy.Ghost.Ghost)pool.Pop(Load<PoolItemSO>(Root+"NKY/So/GhostPoolItem.asset"));
        var body=Read<SpriteRenderer>(pc.GetComponentInChildren<HitReaction>(),"body");
        soul.SetData(DataOf(id),body);
        var dmg=new DamageData(1f,Vector2.zero,soul.HitBox,true);
        soul.HitBox.ApplyDamage(dmg);
        if (!soul.IsDead)throw new Exception("Soul not collected "+id);
        typeof(AgentWeaponHandler).GetMethod("HandleAttackSuccess",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(pc.WeaponHandler,new object[]{dmg});
    }
    static string[] ids={"EliteCreperEnemy","EliteEziralEnemy 2","EliteMisailEnemy 1","EliteStaticEnemy","EliteThonderEnemy","EniteSniperEnemy"};
    static Mouse mouse;
    static void Click(bool down)
    {
        InputSystem.QueueStateEvent(mouse, new MouseState{position=new Vector2(-80,-80)}.WithButton(MouseButton.Left,down));
    }
    static ESCUI Menu()=>Object.FindFirstObjectByType<ESCUI>();
    static string SceneName()=>SceneManager.GetActiveScene().name;
    static void Toggle()=>Menu().SendMessage("TogglePause");
    static System.Collections.IEnumerator Smoke(PlayerController pc)
    {
        pc.GetComponentInChildren<HealthTaker>(true).StopTaking();
        pc.HealthCompo.TakeHeal(1000);
        yield return new WaitForSeconds(.8f);
        foreach(var enemy in Object.FindObjectsByType<AbstractEnemy>(FindObjectsSortMode.None))enemy.gameObject.SetActive(false);
        pc.WeaponHandler.ChangeWeapon(WeaponType.Razer);
        yield return null;
        var laser=pc.WeaponHandler.CurrentWeapon as WeaponRazer;
        Check(laser!=null,"laser equipped");
        mouse=InputSystem.AddDevice<Mouse>();
        int presses=0,releases=0;
        pc.PlayerInput.OnAttackPressed+=down=>{if(down) presses++; else releases++;};
        Click(true);
        yield return new WaitForSeconds(.75f);
        Check(Read<bool>(laser,"_isCharging") && presses==1,"laser charging");
        Time.timeScale=.65f;
        Toggle();
        yield return null;
        float clock=Time.time;
        var keyboard=InputSystem.AddDevice<Keyboard>();
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.Digit1,Key.LeftShift));
        yield return new WaitForSecondsRealtime(.45f);
        Check(Time.timeScale==0 && clock==Time.time && Read<GameObject>(Menu(),"target").activeInHierarchy,"KDH clock stopped");
        Check(pc.PlayerInput.InputDir==Vector3.zero && !pc.Dasher.IsDashing && pc.WeaponHandler.CurrentWeapon==laser,"move dash weapon blocked");
        Check(Read<bool>(laser,"_isCharging") && releases==0,"pause preserves charge");
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());
        yield return null;
        InputSystem.RemoveDevice(keyboard);
        Toggle();
        Check(Time.timeScale==.65f,"restore 0.65");
        Time.timeScale=1f;
        yield return null;
        Click(false);
        yield return null;
        Check(releases==1 && !Read<bool>(laser,"_isCharging") && Object.FindFirstObjectByType<RazerBeam>()!=null,"release produces beam");
        yield return new WaitForSeconds(.6f);
        Toggle();
        Read<Button>(Menu(),"mainMenuButton").onClick.Invoke();
        var fader=Object.FindFirstObjectByType<SceneFader>();
        Check(fader!=null,"main menu fade");
        fader.StartCoroutine(ContinueChecks());
        while(true)yield return null;
    }
    static System.Collections.IEnumerator ContinueChecks()
    {
        var iter=Flow();
        while(true){
            try{if(!iter.MoveNext()) break;}catch(Exception ex){Line("FAIL "+ex);break;}
            yield return iter.Current;
        }
        if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);
        Stop();
    }
    static System.Collections.IEnumerator Flow()
    {
        for(float end=Time.realtimeSinceStartup+12;SceneName()!="RushTitle" && Time.realtimeSinceStartup<end;)yield return null;
        yield return new WaitForSecondsRealtime(1.25f);
        Check(SceneName()=="RushTitle" && Time.timeScale==1,"RushTitle time normal");
        ScreenCapture.CaptureScreenshot("Library/NextTitle.png");
        yield return new WaitForSecondsRealtime(.24f);
        var button=Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b=>b.name=="Tutorial");
        button.onClick.Invoke();
        for(float end=Time.realtimeSinceStartup+12;SceneName()!="KDH_Tutorial" && Time.realtimeSinceStartup<end;)yield return null;
        yield return new WaitForSecondsRealtime(1.35f);
        Check(SceneName()=="KDH_Tutorial" && Menu()!=null,"Tutorial from title");
        int scene=SceneManager.GetActiveScene().handle;
        Toggle();
        yield return new WaitForSecondsRealtime(.45f);
        Check(Time.timeScale==0,"tutorial paused");
        ScreenCapture.CaptureScreenshot("Library/NextPause.png");
        yield return new WaitForSecondsRealtime(.24f);
        Read<Button>(Menu(),"restartButton").onClick.Invoke();
        for(float end=Time.realtimeSinceStartup+12;SceneManager.GetActiveScene().handle==scene && Time.realtimeSinceStartup<end;)yield return null;
        yield return new WaitForSecondsRealtime(1.4f);
        Check(SceneName()=="KDH_Tutorial" && SceneManager.GetActiveScene().handle!=scene && Time.timeScale==1,"tutorial restart stays in tutorial");
        var tut=Object.FindFirstObjectByType<TutorialSystem>();
        var blocks=Read<GameObject[]>(tut,"blocks");
        var pc=Object.FindFirstObjectByType<PlayerController>();
        ScreenCapture.CaptureScreenshot("Library/NextTutorial.png");
        yield return new WaitForSecondsRealtime(.2f);
        int events=0;
        pc.PlayerInput.OnAttackPressed+=_=>events++;
        Toggle();
        for(int i=0;i<2;i++){
            Click(true);yield return null; Click(false);yield return null;
        }
        Check(Time.timeScale==0 && events==0,"menu consumes clicks");
        Read<Button>(Menu(),"background").onClick.Invoke();
        yield return new WaitForSeconds(.65f);
        for(int i=1;i<=5;i++){
            Click(true);yield return null;Click(false);yield return new WaitForSeconds(.72f);
            Check(blocks[0].activeSelf==(i<4) && blocks[1].activeSelf==(i<5),"tutorial gate "+i);
        }
        InputSystem.RemoveDevice(mouse);
        var enemies=Read<HealthCompo[]>(tut,"enemyHealthCompos");
        Check(enemies.Length==2 && blocks[2].activeSelf && blocks[3].activeSelf,"two tutorial enemies");
        foreach(var hp in enemies) hp.TakeDamage(1000);
        yield return new WaitForSeconds(1.3f);
        Check(!blocks[2].activeSelf&&!blocks[3].activeSelf,"exit opens");
        var zone=Object.FindFirstObjectByType<TutorialElevatorTeleportZone>();
        Check(zone.GetComponents<ElevatorTeleportZone>().Length==1,"only tutorial trigger");
        var rb=pc.Mover.RbCompo;
        rb.linearVelocity=Vector2.zero;
        rb.position=zone.GetComponent<Collider2D>().bounds.center;
        for(float end=Time.realtimeSinceStartup+15;SceneName()!="KDH" && Time.realtimeSinceStartup<end;)yield return null;
        yield return new WaitForSecondsRealtime(1.35f);
        Check(SceneName()=="KDH" && Time.timeScale==1 && Menu()!=null,"elevator to KDH");
        pc=Object.FindFirstObjectByType<PlayerController>();
        Check(pc!=null && pc.isActiveAndEnabled,"KDH player ready");
        pc.GetComponentInChildren<HealthTaker>(true).StopTaking();
        pc.HealthCompo.TakeHeal(1000);
        foreach(var enemy in Object.FindObjectsByType<AbstractEnemy>(FindObjectsSortMode.None))enemy.gameObject.SetActive(false);
        var pool=_TevLib.ServiceLocatorSystem.ServiceLocator.GetService<IPoolingService>();
        var key=Load<PoolItemSO>(Root+"NKY/So/Enemy/EnemyPoolItem.asset");
        var actors=new AbstractEnemy[ids.Length];
        var starts=new int[ids.Length];
        int hits=0;
        pc.HealthCompo.OnHit+=_=>hits++;
        for(int i=0;i<ids.Length;i++){
            var e=(AbstractEnemy)pool.Pop(key);
            actors[i]=e;
            e.SetEnemy(DataOf(ids[i]));
            e.AgentGraphCompo.enabled=false;
            e.AgentGraphCompo.BlackboardReference.SetVariableValue("TargetGo",pc.gameObject);
            e.transform.position=pc.transform.position+Quaternion.Euler(0,0,i*60)*Vector3.right*2.8f;
            int captured=i;
            e.SkillCompo.OnStartSkill+=()=>starts[captured]++;
            Check(e.SkillCompo.SkillData!=null && !e.SkillCompo.CanUseSkill,"initial cooldown "+ids[i]);
        }
        for(int round=1;round<=2;round++) {
            int previous=hits;
            for(float end=Time.time+10;actors.Any(e=>!e.SkillCompo.CanUseSkill)&&Time.time<end;){
                pc.HealthCompo.TakeHeal(1000);
                yield return null;
            }
            Check(actors.All(e=>e.SkillCompo.CanUseSkill),"ready "+round);
            foreach(var e in actors)e.SkillCompo.SkillAsync(e.destroyCancellationToken).Forget();
            Line("casts "+string.Join(",",starts));
            Check(starts.All(n=>n==round),"all six casts "+round);
            for(float end=Time.time+7;actors.Any(e=>e.SkillCompo.IsUsingSkill)&&Time.time<end;){
                pc.HealthCompo.TakeHeal(1000);
                yield return null;
            }
            Check(actors.All(e=>!e.SkillCompo.IsUsingSkill),"finished "+round);
            yield return new WaitForSeconds(.65f);
            Line("Damage events "+round+" "+(hits-previous));
            Check(!pc.IsDead,"survived "+round);
        }
        foreach(var e in actors)pool.Push(e);
        var normal=(AbstractEnemy)pool.Pop(key);
        normal.SetEnemy(DataOf("NormalSniperEnemy"));
        normal.AgentGraphCompo.enabled=false;
        Check(normal.SkillCompo.SkillData==null && !normal.IsDead && !normal.EnemyData.CanStealSkill,"normal recycled without skill");
        pool.Push(normal);
        pc.WeaponHandler.ChangeWeapon(WeaponType.Punch);
        yield return new WaitForSeconds(1.2f);
        IcathianRainJJW saved=null;
        for(int round=1;round<=2;round++){
            Acquire(pc,ids[2]);
            var rain=pc.GetComponentInChildren<IcathianRainJJW>();
            Check(rain!=null && (round==1 || rain==saved),"missile instance "+round);
            saved=rain;
            yield return new WaitForSeconds(1.2f);
            Check(rain.isActiveAndEnabled && Read<float>(rain,"_targetDeadline")>Time.time,"waiting for target "+round);
            var dummy=(AbstractEnemy)pool.Pop(key);
            dummy.SetEnemy(DataOf("EliteCreperEnemy"));
            dummy.AgentGraphCompo.enabled=false;
            dummy.transform.position=pc.transform.position+Vector3.right*4f;
            int taken=0;
            dummy.HealthCompo.OnHit+=_=>taken++;
            for(float end=Time.time+6;rain.isActiveAndEnabled && Time.time<end;)yield return null;
            Line("missile waves "+Read<int>(rain,"_wave")+" hits "+taken);
            Check(!rain.isActiveAndEnabled && Read<int>(rain,"_wave")==3 && taken>0,"three waves hit and returned "+round);
            if(dummy.gameObject.activeSelf && !dummy.IsDead)pool.Push(dummy);
            yield return new WaitForSeconds(.75f);
        }
        int handle=SceneManager.GetActiveScene().handle;
        Toggle();
        Read<Button>(Menu(),"restartButton").onClick.Invoke();
        for(float end=Time.realtimeSinceStartup+12;SceneManager.GetActiveScene().handle==handle && Time.realtimeSinceStartup<end;)yield return null;
        yield return new WaitForSecondsRealtime(1.2f);
        Check(SceneName()=="KDH" && SceneManager.GetActiveScene().handle!=handle && Time.timeScale==1,"restart KDH");
        Line("COMPLETE");
    }
}
