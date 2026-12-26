using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// A normal per-user Windows Startup folder shortcut, created only by opting in.
internal static class StartupLink {
 const string Marker="AirPods Wake - optional startup shortcut";
 static string LinkPath {get {var folder=Environment.GetFolderPath(Environment.SpecialFolder.Startup);if(String.IsNullOrEmpty(folder))throw new IOException("Startup folder unavailable.");return Path.Combine(folder,"AirPods Wake.lnk");}}
 internal static bool Exists(){try{return File.Exists(LinkPath)&&ReadField(LinkPath,"Description")==Marker;}catch{return false;}}
 static object Invoke(object obj,string name,BindingFlags flags,params object[] args){return obj.GetType().InvokeMember(name,flags,null,obj,args);}
 static object Shell(){var t=Type.GetTypeFromProgID("WScript.Shell");if(t==null)throw new IOException("Windows Shell shortcuts unavailable.");return Activator.CreateInstance(t);}
 static void Free(object o){if(o!=null&&Marshal.IsComObject(o))Marshal.ReleaseComObject(o);}
 static string ReadField(string path,string field){object shell=null,link=null;try{shell=Shell();link=Invoke(shell,"CreateShortcut",BindingFlags.InvokeMethod,path);return Convert.ToString(Invoke(link,field,BindingFlags.GetProperty));}finally{Free(link);Free(shell);}}
 static void ValidateExe(string exe){if(!Path.IsPathRooted(exe)||!File.Exists(exe))throw new IOException("Executable unavailable.");}
 static bool Same(string a,string b){return String.Equals(a,b,StringComparison.OrdinalIgnoreCase);}
 static bool Matches(string path,string exe){return File.Exists(path)&&ReadField(path,"Description")==Marker&&Same(ReadField(path,"TargetPath"),exe)&&Same(ReadField(path,"WorkingDirectory"),Path.GetDirectoryName(exe));}
 static void Write(string path,string exe,string description){
  ValidateExe(exe);
  object shell=null,link=null;try{shell=Shell();link=Invoke(shell,"CreateShortcut",BindingFlags.InvokeMethod,path);Invoke(link,"TargetPath",BindingFlags.SetProperty,exe);Invoke(link,"WorkingDirectory",BindingFlags.SetProperty,Path.GetDirectoryName(exe));Invoke(link,"Description",BindingFlags.SetProperty,description);Invoke(link,"Arguments",BindingFlags.SetProperty,"");Invoke(link,"Save",BindingFlags.InvokeMethod);}
  finally{Free(link);Free(shell);}
 }
 static void Create(string path,string exe){
  if(File.Exists(path))throw new IOException("Shortcut already exists.");
  Write(path,exe,Marker);
  if(!Matches(path,exe))throw new IOException("Startup shortcut verification failed.");
 }
 // Repair an existing opt-in only. Never create an entry, overwrite an unrelated link,
 // change StartupApproved, or touch a different user's startup folder.
 static bool Repair(string path,string exe){
  if(!File.Exists(path)||ReadField(path,"Description")!=Marker)return false;
  ValidateExe(exe);
  if(Matches(path,exe))return false;
  Write(path,exe,Marker);
  if(!Matches(path,exe))throw new IOException("Startup shortcut update verification failed.");
  return true;
 }
 static void Remove(string path){
  if(!File.Exists(path))return;
  if(ReadField(path,"Description")!=Marker)throw new IOException("Existing shortcut is not owned by AirPods Wake.");
  File.Delete(path);if(File.Exists(path))throw new IOException("Cannot remove startup shortcut.");
 }
 internal static void Set(bool enabled){if(enabled)Create(LinkPath,Application.ExecutablePath);else Remove(LinkPath);}
 internal static bool RepairExisting(){return Repair(LinkPath,Application.ExecutablePath);}
 internal static string Probe(string directory){
  var root=Path.Combine(directory,"startup-test-"+Guid.NewGuid().ToString("N"));
  var oldDir=Path.Combine(root,"Old folder");var newDir=Path.Combine(root,"New folder");
  var oldExe=Path.Combine(oldDir,"AirPods Wake.exe");var newExe=Path.Combine(newDir,"AirPods Wake.exe");
  var file=Path.Combine(root,"AirPods Wake.lnk");
  Directory.CreateDirectory(oldDir);Directory.CreateDirectory(newDir);
  try{
   File.Copy(Application.ExecutablePath,oldExe);
   if(Repair(file,oldExe)||File.Exists(file))throw new IOException("Opt-out probe failed.");
   Create(file,oldExe);if(!Matches(file,oldExe)||Repair(file,oldExe))throw new IOException("Create/idempotency probe failed.");
   File.Move(oldExe,newExe);
   if(!Repair(file,newExe)||!Matches(file,newExe)||Repair(file,newExe))throw new IOException("Moved executable repair probe failed.");
   Remove(file);if(File.Exists(file)||Repair(file,newExe))throw new IOException("Shortcut removal failed.");
   Write(file,newExe,"Unrelated shortcut");var before=File.ReadAllBytes(file);
   if(Repair(file,newExe)||!String.Equals(Convert.ToBase64String(before),Convert.ToBase64String(File.ReadAllBytes(file)),StringComparison.Ordinal))throw new IOException("Foreign shortcut protection failed.");
   bool refused=false;try{Remove(file);}catch(IOException){refused=true;}
   if(!refused||!File.Exists(file))throw new IOException("Foreign shortcut removal protection failed.");
   return "Startup shortcut tests passed: opt-out, create, idempotency, actual EXE move and repair, removal, foreign-link protection (temporary build folder only).";
  }
  finally{
   if(File.Exists(file))File.Delete(file);
   if(File.Exists(oldExe))File.Delete(oldExe);if(File.Exists(newExe))File.Delete(newExe);
   Directory.Delete(oldDir);Directory.Delete(newDir);Directory.Delete(root);
  }
 }
}
