#if UNITY_5_3_OR_NEWER
using UnityEngine;
using System.IO;
using Bablo;

[RequireComponent(typeof(Camera))]
public sealed class Babushka : MonoBehaviour {
 Game game;
 Texture2D buffer;
 Soundtrack soundtrack;
 int rate;
 Rect viewport;
 AudioSource source;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void EnsurePlayer(){
  if(FindAnyObjectByType<Babushka>()!=null)return;
  var cam=Camera.main;
  if(cam==null){cam=new GameObject("Babushka Camera").AddComponent<Camera>();cam.gameObject.AddComponent<AudioListener>();}
  cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;
  cam.gameObject.AddComponent<Babushka>();
 }
 static bool Writable(string folder){
  try{
   if(!Directory.Exists(folder))Directory.CreateDirectory(folder);
   string probe=Path.Combine(folder,"test-"+System.Guid.NewGuid().ToString("N")+".tmp");
   using(File.Create(probe)){}
   File.Delete(probe);
   return true;
  }catch(System.Exception){return false;}
 }
 static string ProfilePath(){
  string normal=Application.persistentDataPath;
  if(Application.isEditor||Writable(normal))return normal;
  var portable=Path.Combine(Path.GetDirectoryName(Application.dataPath),"Saves");
  return Writable(portable)?portable:null;
 }
 // Exercise the packaged player's actual Mono runtime and serializer, isolated from user slots.
 static void SelfCheck(string root){
  string path=root==null?null:Path.Combine(root,"Check-"+System.Guid.NewGuid().ToString("N"));
  try{
   var g=new Game(path);g.Pick(1);g.p.seen=true;g.Home();g.StartRun(224);
   if(g.view!=View.Run)throw new System.Exception("Run start failed "+g.files.error);
   g.Interact();
   var safe=g.room.props.Find(x=>x.kind==Kind.Safe);g.player=safe.pos;
   if(!g.Secure(safe))throw new System.Exception("Banking failed "+g.files.error);
   if(path!=null)g=new Game(path);
   g.Pick(1);g.Pick(1);
   if(g.p.locker.Count!=1||g.p.parcel.Count!=0)throw new System.Exception("Recovery failed");
   g.StartRun(123);
   int sides=0;
   for(int i=1;i<=128;i++){
    var door=g.room.doors[i%g.room.doors.Count];
    g.room.npcs.Clear();g.player=door.pos;
    g.Interact();
    if(g.room.number!=i)throw new System.Exception("Door interaction moved player");
    bool crossing=false;
    for(int tick=0;tick<75&&g.room.number==i;tick++){
     var before=g.WorldPosition;
     g.Step(.016f,new InputFrame{move=Room.Out[door.id]});
     if((g.WorldPosition-before).Len>4.4f)throw new System.Exception("Discontinuous motion");
     if(!crossing&&g.InPassage){crossing=true;g.Draw();}
    }
    if(!crossing)throw new System.Exception("No passage");
    g.Draw();
    if(g.room.number!=i+1||g.room.seed!=door.nextSeed||!g.room.Valid())throw new System.Exception("Bad room "+i);
    sides|=1<<door.id;
   }
   if(sides!=15)throw new System.Exception("Missing direction");
   g.End(0);
   if(!g.Save())throw new System.Exception("Save failed "+g.files.error);
   if(path!=null){
    g=new Game(path);g.Pick(1);
    if(g.p.escapes!=1||g.p.best!=129||g.p.locker.Count!=1)throw new System.Exception("Post-run reload failed");
    if(!File.Exists(g.files.FileAt(1)+".bak"))throw new System.Exception("Missing backup");
    File.WriteAllText(g.files.FileAt(1),"invalid");
    var saved=g.files.Load(1,out string restored);
    if(saved==null||saved.escapes!=1||restored!="Backup restored")throw new System.Exception("Backup failed");
   }
   Debug.Log("BABLO PASS / "+(path==null?"guest":"disk + backup")+" / checkout, reload, continuous movement, four directions and 128 rooms");
   Application.Quit(0);
  }catch(System.Exception ex){Debug.LogError("BABLO FAIL "+ex);Application.Quit(1);}
  finally{
   if(path!=null&&Directory.Exists(path)){
    foreach(string f in new[]{"slot-1.json","settings.json"})foreach(string ext in new[]{"",".new",".bak"})
     File.Delete(Path.Combine(path,f+ext));
    Directory.Delete(path);
   }
  }
 }
 void Awake(){
  var destination=ProfilePath();
  if(!Application.isEditor&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-babushka-check")>=0){
   enabled=false;SelfCheck(destination);return;
  }
  game=new Game(destination);
  if(destination!=null&&destination!=Application.persistentDataPath)game.Tell("Local saves / Saves folder beside the game");
  buffer=new Texture2D(Game.Width,Game.Height,TextureFormat.BGRA32,false);
  buffer.filterMode=FilterMode.Point;
  buffer.wrapMode=TextureWrapMode.Clamp;
  Application.targetFrameRate=60;
  rate=AudioSettings.outputSampleRate;
  soundtrack=new Soundtrack();
  game.Sound=soundtrack.Play;
  source=gameObject.AddComponent<AudioSource>();
  source.spatialBlend=0;source.loop=true;source.playOnAwake=false;
  source.clip=AudioClip.Create("Bablo Radio",Mathf.Max(rate,44100),1,Mathf.Max(rate,44100),true,FillRadio);
  source.Play();
  game.resize=true;
 }
 void FillRadio(float[] data){
  if(rate>0&&soundtrack!=null)soundtrack.Mix(data,1,rate);
 }
 static bool Down(KeyCode c)=>Input.GetKeyDown(c);
 static int Held(KeyCode c)=>Input.GetKey(c)?1:0;
 void Update(){
  float scale=Mathf.Min(Screen.width/640f,Screen.height/360f);
  if(scale<=0)return;
  viewport=new Rect((Screen.width-640*scale)/2,(Screen.height-360*scale)/2,640*scale,360*scale);
  Vector3 mouse=Input.mousePosition;
  var input=new InputFrame{
   move=new V(Held(KeyCode.D)-Held(KeyCode.A),Held(KeyCode.S)-Held(KeyCode.W)),
   mouse=new V((mouse.x-viewport.x)/scale,(Screen.height-mouse.y-viewport.y)/scale),
   click=Input.GetMouseButtonDown(0),lmb=Input.GetMouseButton(0),rmb=Input.GetMouseButton(1),
   map=Input.GetKey(KeyCode.M),e=Down(KeyCode.E),tab=Down(KeyCode.Tab),esc=Down(KeyCode.Escape),enter=Down(KeyCode.Return),
   quick=Down(KeyCode.Q),heal=Down(KeyCode.F),repair=Down(KeyCode.R),quests=Down(KeyCode.J),
   dodge=Down(KeyCode.Space),fullscreen=Down(KeyCode.F11),scroll=-(int)Input.mouseScrollDelta.y
  };
  game.Step(Time.unscaledDeltaTime,input);
  game.Draw();
  buffer.SetPixelData(game.frame,0);buffer.Apply(false,false);
  soundtrack.mood=game.music;soundtrack.gain=game.opt.volume;
  if(game.resize){
   int w=Game.widths[game.opt.res];
   if(!Application.isEditor)Screen.SetResolution(w,w*9/16,game.opt.full?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
   game.resize=false;
  }
  Cursor.visible=game.view!=View.Run||game.panel!=Panel.None;
  if(game.quit){
   game.quit=false;
#if UNITY_EDITOR
   UnityEditor.EditorApplication.isPlaying=false;
#else
   Application.Quit();
#endif
  }
 }
 void OnGUI(){
  if(Event.current.type==EventType.Repaint&&buffer!=null)GUI.DrawTextureWithTexCoords(viewport,buffer,new Rect(0,1,1,-1),false);
 }
 void OnApplicationFocus(bool focused){if(!focused&&game!=null)game.FocusLost();}
 void OnApplicationQuit(){game?.Close();}
 void OnDestroy(){Cursor.visible=true;if(source!=null)Destroy(source.clip);if(buffer!=null)Destroy(buffer);}
}
#endif
