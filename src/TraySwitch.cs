using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

[ComImport,Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface TraySessionManager {
 [PreserveSig]int GetAudioSessionControl(ref Guid id,uint flags,out IntPtr c);
 [PreserveSig]int GetSimpleAudioVolume(ref Guid id,uint flags,out IntPtr v);
 [PreserveSig]int GetSessionEnumerator(out TraySessionEnumerator e);
}
[ComImport,Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface TraySessionEnumerator {[PreserveSig]int GetCount(out int n);[PreserveSig]int GetSession(int i,out TraySessionControl c);}
[ComImport,Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface TraySessionControl {
 [PreserveSig]int GetState(out int state);
 [PreserveSig]int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)]out string n);
 [PreserveSig]int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)]string n,ref Guid g);
 [PreserveSig]int GetIconPath([MarshalAs(UnmanagedType.LPWStr)]out string s);
 [PreserveSig]int SetIconPath([MarshalAs(UnmanagedType.LPWStr)]string s,ref Guid g);
 [PreserveSig]int GetGroupingParam(out Guid g);
 [PreserveSig]int SetGroupingParam(ref Guid g,ref Guid x);
 [PreserveSig]int RegisterAudioSessionNotification(IntPtr p);
 [PreserveSig]int UnregisterAudioSessionNotification(IntPtr p);
 [PreserveSig]int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)]out string s);
 [PreserveSig]int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)]out string s);
 [PreserveSig]int GetProcessId(out uint pid);
}
// Windows internal PolicyConfig: explicit manual output routing only.
// No permission, format, driver, level, or unrelated endpoint changes.
[ComImport,Guid("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9")] class PolicyClient {}
[ComImport,Guid("F8679F50-850A-41CF-9C72-430F290290C8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface TrayPolicy {
 [PreserveSig]int Slot0();[PreserveSig]int Slot1();[PreserveSig]int Slot2();[PreserveSig]int Slot3();[PreserveSig]int Slot4();
 [PreserveSig]int Slot5();[PreserveSig]int Slot6();[PreserveSig]int Slot7();[PreserveSig]int Slot8();[PreserveSig]int Slot9();
 [PreserveSig]int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)]string endpoint,int role);

}
internal sealed class TraySnapshot {
 public Endpoint Hfp,Stereo,Capture;
 public bool MicActive,OtherHfpRender; public List<uint> CapturePids=new List<uint>(),RenderPids=new List<uint>();

 public string[] Defaults;
}
internal static class TrayAudio {
 internal static void Free(object o){if(o!=null&&Marshal.IsComObject(o))Marshal.ReleaseComObject(o);}
 internal static void Check(int hr){if(hr<0)Marshal.ThrowExceptionForHR(hr);}
 internal static string Default(int flow,int role){
  IMMDeviceEnumerator e=null;IMMDevice d=null;
  try{e=(IMMDeviceEnumerator)new MMEnumerator();int hr=e.GetDefaultAudioEndpoint(flow,role,out d);if(hr<0)return null;string id;Check(d.GetId(out id));return id;}finally{Free(d);Free(e);}
 }
 internal static bool IsStereo(Endpoint ep){return ep.Flow==0&&ep.Name.IndexOf("AirPods",StringComparison.OrdinalIgnoreCase)>=0&&ep.Name.IndexOf("Stereo",StringComparison.OrdinalIgnoreCase)>=0&&!Audio.IsHfp(ep);}
 static bool SameGroup(Endpoint a,Endpoint b){return a!=null&&b!=null&&a.Container!=Guid.Empty&&a.Container==b.Container;}
 static Endpoint Unique(List<Endpoint> list,Endpoint anchor){
  if(list.Count==1)return list[0];
  if(anchor!=null&&anchor.Container!=Guid.Empty){
   var found=list.FindAll(x=>SameGroup(x,anchor));
   if(found.Count==1)return found[0];
  }
  return null;
 }
 internal static List<uint> Active(string id){
  IMMDeviceEnumerator e=null;IMMDevice dev=null;object o=null;TraySessionEnumerator s=null;var list=new List<uint>();
  try{
   e=(IMMDeviceEnumerator)new MMEnumerator();Check(e.GetDevice(id,out dev));Guid g=typeof(TraySessionManager).GUID;Check(dev.Activate(ref g,23,IntPtr.Zero,out o));Check(((TraySessionManager)o).GetSessionEnumerator(out s));
   int n;Check(s.GetCount(out n));for(int i=0;i<n;i++){TraySessionControl c=null;try{Check(s.GetSession(i,out c));int st;Check(c.GetState(out st));if(st==1){uint pid;Check(c.GetProcessId(out pid));list.Add(pid);}}finally{Free(c);}}
   return list;
  }finally{Free(s);Free(o);Free(dev);Free(e);}
 }
 internal static TraySnapshot Read(){
  var re=Audio.Endpoints(0);var ca=Audio.Endpoints(1);var s=new TraySnapshot();
  s.Defaults=new[]{Default(0,0),Default(0,1),Default(0,2)};
  string input=Default(1,0);Endpoint anchor=ca.Find(x=>x.Id==input&&x.Name.IndexOf("AirPods",StringComparison.OrdinalIgnoreCase)>=0);
  if(anchor==null)anchor=re.Find(x=>x.Id==s.Defaults[1]&&(Audio.IsHfp(x)||IsStereo(x)));
  var microphones=ca.FindAll(x=>x.Name.IndexOf("AirPods",StringComparison.OrdinalIgnoreCase)>=0&&(x.Name.IndexOf("Hands",StringComparison.OrdinalIgnoreCase)>=0||x.Name.IndexOf("Headset",StringComparison.OrdinalIgnoreCase)>=0||x.Name.IndexOf("Головной",StringComparison.OrdinalIgnoreCase)>=0));
  s.Capture=Unique(microphones,anchor);
  s.Hfp=Unique(re.FindAll(Audio.IsHfp),s.Capture??anchor);s.Stereo=Unique(re.FindAll(IsStereo),s.Hfp??anchor);
  if(s.Capture!=null&&s.Hfp!=null&&s.Capture.Container!=Guid.Empty&&s.Hfp.Container!=Guid.Empty&&!SameGroup(s.Capture,s.Hfp))s.Capture=null;
  if(s.Hfp!=null&&s.Stereo!=null&&s.Hfp.Container!=Guid.Empty&&s.Stereo.Container!=Guid.Empty&&!SameGroup(s.Hfp,s.Stereo))s.Stereo=null;
  if(s.Capture!=null){s.CapturePids=Active(s.Capture.Id);s.MicActive=s.CapturePids.Count>0;}
  if(s.Hfp!=null){
   uint me=(uint)Process.GetCurrentProcess().Id;
   s.RenderPids=Active(s.Hfp.Id).FindAll(pid=>pid!=me);s.OtherHfpRender=s.RenderPids.Count>0;

  }
  return s;
 }
 internal static bool PolicyAvailable(){object o=null;try{o=new PolicyClient();return o is TrayPolicy;}catch{return false;}finally{Free(o);}}
 internal static void Set(string id,int role){object o=null;try{o=new PolicyClient();Check(((TrayPolicy)o).SetDefaultEndpoint(id,role));if(!String.Equals(Default(0,role),id,StringComparison.OrdinalIgnoreCase))throw new IOException("Windows did not apply the output route.");}finally{Free(o);}}
}
internal sealed class RenderRoute {
 readonly string[] original=new string[3], last=new string[3]; readonly bool[] changed=new bool[3];
 internal void Switch(Endpoint target){
  if(target==null||target.Flow!=0)throw new ArgumentException("Render endpoint only");
  for(int r=0;r<3;r++){
   string now=TrayAudio.Default(0,r);if(now==target.Id)continue;
   if(!changed[r])original[r]=now;
   else if(now!=last[r])original[r]=now; // a user/system change supersedes our prior saved route
   changed[r]=true;last[r]=target.Id;TrayAudio.Set(target.Id,r);
  }
 }
 internal void Restore(){
  var list=Audio.Endpoints(0);
  for(int r=0;r<3;r++)if(changed[r]&&original[r]!=null&&TrayAudio.Default(0,r)==last[r]&&list.Exists(x=>x.Id==original[r])){
   try{TrayAudio.Set(original[r],r);}catch{}
  }
 }
}

internal enum TrayMode { Auto, Talk, Music }
internal static class TrayArt {
 [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
 internal static Bitmap Draw(Color accent,int size){
  var bmp=new Bitmap(size,size,System.Drawing.Imaging.PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(bmp)){
   g.Clear(Color.Transparent);g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(size/64f,size/64f);
   using(var back=new LinearGradientBrush(new Rectangle(4,4,56,56),Color.FromArgb(29,48,68),Color.FromArgb(8,19,30),45f))
   using(var rim=new Pen(Color.FromArgb(145,accent),2f))
   {g.FillEllipse(back,3,3,58,58);g.DrawEllipse(rim,4,4,56,56);}
   using(var pen=new Pen(Color.FromArgb(235,249,250),5.5f)){pen.StartCap=LineCap.Round;pen.EndCap=LineCap.Round;g.DrawArc(pen,13,12,38,34,185,170);}
   using(var w=new SolidBrush(Color.WhiteSmoke)){
    g.FillEllipse(w,12,28,12,17);g.FillRectangle(w,16,36,6,14);g.FillEllipse(w,40,28,12,17);g.FillRectangle(w,42,36,6,14);
   }
   using(var a=new SolidBrush(accent)){g.FillEllipse(a,25,42,14,14);}
   using(var p=new Pen(Color.FromArgb(13,25,33),1.8f)){p.StartCap=LineCap.Round;p.EndCap=LineCap.Round;g.DrawLine(p,29,49,31,51);g.DrawLine(p,31,51,35,46);}
  }return bmp;
 }
 internal static Icon Make(Color accent){
  using(var bmp=Draw(accent,32)){IntPtr h=bmp.GetHicon();try{using(var wrap=Icon.FromHandle(h))return (Icon)wrap.Clone();}finally{DestroyIcon(h);}}
 }
}

internal static class WakeLogic{
 internal static bool ShouldPrime(TrayMode mode,bool capture,bool warmed,bool externalRender){return mode!=TrayMode.Music&&capture&&!warmed&&!externalRender;}
}
internal sealed class TrayController:ApplicationContext {
 [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);

 readonly NotifyIcon tray;readonly ToolStripMenuItem automatic,talk,music,startup,exit;
 readonly System.Windows.Forms.Timer timer;readonly RenderRoute router=new RenderRoute();
 readonly Icon autoIcon=TrayArt.Make(Color.DeepSkyBlue),talkIcon=TrayArt.Make(Color.FromArgb(80,230,130)),musicIcon=TrayArt.Make(Color.FromArgb(184,135,255)),waitIcon=TrayArt.Make(Color.Orange);
 TrayMode mode=TrayMode.Auto;CancellationTokenSource pulseCts;Task pulse;volatile bool started;
 bool busy,exiting,warmed,wasActive,blocked;int epoch,pulseEpoch,attempts;
 string captureId="",intent="",error="";DateTime retryAt=DateTime.MinValue;
 string T(string r,string en){return Loc.T(r,en);}
 internal TrayController(){
  var menu=new ContextMenuStrip();
  automatic=new ToolStripMenuItem(T("Авто","Auto"));talk=new ToolStripMenuItem(T("Разговор","Talk"));music=new ToolStripMenuItem(T("Музыка","Music"));exit=new ToolStripMenuItem(T("Выход","Exit"));
  automatic.Click+=(s,e)=>Select(TrayMode.Auto);talk.Click+=(s,e)=>Select(TrayMode.Talk);music.Click+=(s,e)=>Select(TrayMode.Music);exit.Click+=(s,e)=>ExitThread();
  startup=new ToolStripMenuItem(T("Запуск с Windows","Start with Windows"));
  startup.Checked=StartupLink.Exists();
  menu.Opening+=(s,e)=>{startup.Checked=StartupLink.Exists();};
  startup.Click+=(s,e)=>{try{bool enable=!StartupLink.Exists();StartupLink.Set(enable);startup.Checked=StartupLink.Exists();Notify(enable?T("Ярлык автозагрузки добавлен.","Startup shortcut added."):T("Ярлык автозагрузки удалён.","Startup shortcut removed."));}catch(Exception ex){startup.Checked=StartupLink.Exists();Notify(T("Не удалось изменить ярлык автозагрузки.","Could not change startup shortcut.")+" "+ex.Message);}};
  menu.Items.Add(automatic);menu.Items.Add(talk);menu.Items.Add(music);menu.Items.Add(new ToolStripSeparator());menu.Items.Add(startup);menu.Items.Add(new ToolStripSeparator());menu.Items.Add(exit);
  tray=new NotifyIcon{Icon=autoIcon,Text="AirPods Wake",Visible=true,ContextMenuStrip=menu};
   try{StartupLink.RepairExisting();}catch(Exception ex){startup.Checked=StartupLink.Exists();Notify(T("Не удалось изменить ярлык автозагрузки.","Could not change startup shortcut.")+" "+ex.Message);}
  tray.MouseUp+=(s,e)=>{if(e.Button==MouseButtons.Left&&!menu.Visible){menu.Show(Cursor.Position);SetForegroundWindow(menu.Handle);}};
  timer=new System.Windows.Forms.Timer{Interval=150};timer.Tick+=(s,e)=>Tick();
  Select(TrayMode.Auto);timer.Start();Tick();
 }
 void Select(TrayMode m){
  if(mode!=m){StopPulse();epoch++;warmed=false;attempts=0;retryAt=DateTime.MinValue;}
  if(m==TrayMode.Auto&&mode!=TrayMode.Auto){try{router.Restore();}catch{}} mode=m;automatic.Checked=m==TrayMode.Auto;talk.Checked=m==TrayMode.Talk;music.Checked=m==TrayMode.Music;
  intent="";blocked=false;error="";
 }
 void StopPulse(){if(pulseCts!=null&&!pulseCts.IsCancellationRequested)pulseCts.Cancel();}
 void CleanPulse(){
  if(pulse==null||!pulse.IsCompleted)return;
  if(pulseEpoch==epoch){if(pulse.IsFaulted){error=pulse.Exception.GetBaseException().Message;retryAt=DateTime.UtcNow.AddMilliseconds(700);}else if(started){warmed=true;error="";}}
  pulseCts.Dispose();pulseCts=null;pulse=null;started=false;
 }
 void Prime(Endpoint ep){
  if(pulse!=null||attempts>=2||DateTime.UtcNow<retryAt)return;
  attempts++;pulseEpoch=epoch;started=false;var c=new CancellationTokenSource();pulseCts=c;
  pulse=Task.Run(()=>Audio.HoldSilent(ep,c.Token,()=>{started=true;c.CancelAfter(250);}));
 }
 void Notify(string msg){tray.BalloonTipTitle="AirPods Wake";tray.BalloonTipText=msg;tray.BalloonTipIcon=ToolTipIcon.Info;tray.ShowBalloonTip(3000);}
 void Status(string msg,Icon icon){var label=(mode==TrayMode.Auto?T("Авто","Auto"):mode==TrayMode.Talk?T("Разговор","Talk"):T("Музыка","Music"))+": "+msg;tray.Text=label.Length>63?label.Substring(0,63):label;if(tray.Icon!=icon)tray.Icon=icon;}
 void Tick(){
  if(busy||exiting)return;busy=true;
  try{
   CleanPulse();var s=TrayAudio.Read();
   if(s.Capture==null||s.Hfp==null||s.Stereo==null){StopPulse();if(wasActive){epoch++;wasActive=false;warmed=false;attempts=0;}captureId="";intent="";Status(T("Ожидание AirPods","waiting for AirPods"),waitIcon);return;}
   if(s.Capture.Id!=captureId||s.MicActive!=wasActive){StopPulse();epoch++;captureId=s.Capture.Id;wasActive=s.MicActive;warmed=false;attempts=0;retryAt=DateTime.MinValue;error="";}
   if(mode==TrayMode.Music){
    StopPulse();if(intent!=s.Stereo.Id){router.Switch(s.Stereo);intent=s.Stereo.Id;}
    if(s.MicActive||s.OtherHfpRender){Status(T("HFP занят приложением","HFP in use"),waitIcon);if(!blocked){blocked=true;Notify(T("Другое приложение удерживает Hands-Free. Завершите голосовую сессию.","Another app holds Hands-Free. End its voice session."));}}
    else{blocked=false;Status(T("Stereo доступен","Stereo available"),musicIcon);}return;
   }
   if(mode==TrayMode.Talk&&intent!=s.Hfp.Id){router.Switch(s.Hfp);intent=s.Hfp.Id;}
   // Automatic mode never changes the Windows default outputs, privacy permissions, or app sessions.
   if(!s.MicActive){StopPulse();Status(mode==TrayMode.Auto?T("ожидание микрофона","waiting for microphone"):T("HFP готов","HFP ready"),mode==TrayMode.Auto?autoIcon:talkIcon);return;}
   if(s.OtherHfpRender)warmed=true;
   if(WakeLogic.ShouldPrime(mode,s.MicActive,warmed,s.OtherHfpRender))Prime(s.Hfp);
   if(pulse!=null)Status(T("импульс HFP","priming HFP"),waitIcon);
   else if(warmed)Status(T("HFP активирован","HFP primed"),talkIcon);
   else if(attempts>=2)Status(T("сбой запуска HFP","HFP initialization failed"),waitIcon);
   else Status(T("ожидание HFP","waiting for HFP"),waitIcon);
  }catch(Exception ex){error=ex.Message;Status(T("проверить звук Windows","check Windows audio"),waitIcon);}
  finally{busy=false;}
 }
 protected override void ExitThreadCore(){
  exiting=true;timer.Stop();StopPulse();if(pulse!=null)try{pulse.Wait(1200);}catch{}
  try{router.Restore();}catch{}tray.Visible=false;tray.Dispose();timer.Dispose();autoIcon.Dispose();talkIcon.Dispose();musicIcon.Dispose();waitIcon.Dispose();base.ExitThreadCore();
 }
}
internal static class TrayProgram{
 [STAThread] public static void Main(string[] args){
  if(args.Length==2&&args[0]=="--icon"){using(var icon=TrayArt.Make(Color.DeepSkyBlue))using(var f=File.Create(args[1]))icon.Save(f);using(var bmp=TrayArt.Draw(Color.DeepSkyBlue,128))bmp.Save(Path.ChangeExtension(args[1],".png"));return;}
  if(args.Length==2&&args[0]=="--startup-probe"){try{File.WriteAllText(args[1],StartupLink.Probe(Path.GetDirectoryName(Path.GetFullPath(args[1]))));}catch(Exception ex){File.WriteAllText(args[1],ex.ToString());Environment.ExitCode=1;}return;}
  if(args.Length==2&&args[0]=="--probe"){
   try{var s=TrayAudio.Read();bool pass=WakeLogic.ShouldPrime(TrayMode.Auto,true,false,false)&&!WakeLogic.ShouldPrime(TrayMode.Auto,true,true,false)&&!WakeLogic.ShouldPrime(TrayMode.Auto,false,false,false)&&!WakeLogic.ShouldPrime(TrayMode.Auto,true,false,true)&&!WakeLogic.ShouldPrime(TrayMode.Music,true,false,false)&&WakeLogic.ShouldPrime(TrayMode.Talk,true,false,false);File.WriteAllText(args[1],Loc.Probe()+Environment.NewLine+"Wake logic tests="+pass+Environment.NewLine+"HFP render="+(s.Hfp!=null)+Environment.NewLine+"Stereo render="+(s.Stereo!=null)+Environment.NewLine+"HFP capture="+(s.Capture!=null)+Environment.NewLine+"Capture session active="+s.MicActive);Environment.ExitCode=pass?0:1;}
   catch(Exception ex){File.WriteAllText(args[1],ex.ToString());Environment.ExitCode=1;}return;
  }
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  bool own;using(var mutex=new Mutex(true,"Local\\DoG_AirPods_Auto_Tray",out own)){if(!own){MessageBox.Show(Loc.T("AirPods Wake уже запущено.","AirPods Auto Tray is already running."));return;}Application.Run(new TrayController());}
 }
}
