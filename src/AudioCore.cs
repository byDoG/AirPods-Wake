using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
[ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] internal class MMEnumerator {}
[ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IMMDeviceEnumerator {
 [PreserveSig] int EnumAudioEndpoints(int flow,uint state,out IMMDeviceCollection devices);
 [PreserveSig] int GetDefaultAudioEndpoint(int flow,int role,out IMMDevice device);
 [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id,out IMMDevice dev);
 [PreserveSig] int RegisterEndpointNotificationCallback(IntPtr callback);
 [PreserveSig] int UnregisterEndpointNotificationCallback(IntPtr callback);
}
[ComImport,Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IMMDeviceCollection {
 [PreserveSig] int GetCount(out uint count);[PreserveSig] int Item(uint index,out IMMDevice device);
}
[ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IMMDevice {
 [PreserveSig] int Activate(ref Guid iid,uint clsctx,IntPtr activation,[MarshalAs(UnmanagedType.IUnknown)]out object obj);
 [PreserveSig] int OpenPropertyStore(uint mode,out IPropertyStore store);
 [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)]out string id);
 [PreserveSig] int GetState(out uint state);
}
[StructLayout(LayoutKind.Sequential)] internal struct PropertyKey {public Guid fmtid;public uint pid;}
[StructLayout(LayoutKind.Explicit,Size=24)] internal struct PropVariant {[FieldOffset(0)]public ushort vt;[FieldOffset(8)]public IntPtr pointer;}
[ComImport,Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IPropertyStore {
 [PreserveSig] int GetCount(out uint n);[PreserveSig] int GetAt(uint n,out PropertyKey k);
 [PreserveSig] int GetValue(ref PropertyKey k,out PropVariant v);[PreserveSig] int SetValue(ref PropertyKey k,ref PropVariant v);[PreserveSig] int Commit();
}
[ComImport,Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IAudioClient {
 [PreserveSig] int Initialize(int mode,uint flags,long duration,long periodicity,IntPtr format,ref Guid session);
 [PreserveSig] int GetBufferSize(out uint frames);[PreserveSig] int GetStreamLatency(out long latency);[PreserveSig] int GetCurrentPadding(out uint frames);
 [PreserveSig] int IsFormatSupported(int mode,IntPtr format,out IntPtr closest);[PreserveSig] int GetMixFormat(out IntPtr format);
 [PreserveSig] int GetDevicePeriod(out long defaultPeriod,out long minimum);[PreserveSig] int Start();[PreserveSig] int Stop();[PreserveSig] int Reset();[PreserveSig] int SetEventHandle(IntPtr ev);
 [PreserveSig] int GetService(ref Guid iid,[MarshalAs(UnmanagedType.IUnknown)]out object obj);
}
[ComImport,Guid("F294ACFC-3146-4483-A7BF-ADDCA7C260E2"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IAudioRenderClient {
 [PreserveSig] int GetBuffer(uint frames,out IntPtr data);[PreserveSig] int ReleaseBuffer(uint frames,uint flags);
}
internal class Endpoint {public string Name,Id; public Guid Container; public int Flow;public override string ToString(){return Name;}}
internal static class Audio {
 [DllImport("ole32.dll")] static extern int PropVariantClear(ref PropVariant pv);
 static void Check(int hr){if(hr<0)Marshal.ThrowExceptionForHR(hr);}
 static void Free(object o){if(o!=null&&Marshal.IsComObject(o))Marshal.ReleaseComObject(o);}
 public static List<Endpoint> Endpoints(int flow,uint stateMask=1){
  IMMDeviceEnumerator e=null;IMMDeviceCollection c=null;var list=new List<Endpoint>();
  try{e=(IMMDeviceEnumerator)new MMEnumerator();Check(e.EnumAudioEndpoints(flow,stateMask,out c));uint n;Check(c.GetCount(out n));
   for(uint i=0;i<n;i++){IMMDevice d=null;IPropertyStore p=null;PropVariant v=new PropVariant();try{Check(c.Item(i,out d));string id;Check(d.GetId(out id));Check(d.OpenPropertyStore(0,out p));var k=new PropertyKey{fmtid=new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"),pid=14};Check(p.GetValue(ref k,out v));string name=v.vt==31?Marshal.PtrToStringUni(v.pointer):id;Guid container=Guid.Empty; var cv=new PropVariant(); try{var ck=new PropertyKey{fmtid=new Guid("8c7ed206-3f8a-4827-b3ab-ae9e1faefc6c"),pid=2}; if(p.GetValue(ref ck,out cv)>=0&&cv.vt==72&&cv.pointer!=IntPtr.Zero)container=(Guid)Marshal.PtrToStructure(cv.pointer,typeof(Guid));}finally{PropVariantClear(ref cv);} list.Add(new Endpoint{Name=name,Id=id,Flow=flow,Container=container});}finally{PropVariantClear(ref v);Free(p);Free(d);}}
   return list;
  }finally{Free(c);Free(e);}
 }
 public static bool IsHfp(Endpoint ep){return ep.Flow==0&&ep.Name.IndexOf("AirPods",StringComparison.OrdinalIgnoreCase)>=0&&(ep.Name.IndexOf("Hands",StringComparison.OrdinalIgnoreCase)>=0||ep.Name.IndexOf("Headset",StringComparison.OrdinalIgnoreCase)>=0||ep.Name.IndexOf("Головной",StringComparison.OrdinalIgnoreCase)>=0);}
 public static void HoldSilent(Endpoint endpoint,CancellationToken cancel,Action activated){
  if(endpoint.Flow!=0)throw new ArgumentException("Render endpoint only");
  IMMDeviceEnumerator e=null;IMMDevice d=null;IAudioClient client=null;IAudioRenderClient render=null;IntPtr fmt=IntPtr.Zero;bool started=false;
  try{
   e=(IMMDeviceEnumerator)new MMEnumerator();Check(e.GetDevice(endpoint.Id,out d));Guid iid=typeof(IAudioClient).GUID;object o;Check(d.Activate(ref iid,23,IntPtr.Zero,out o));client=(IAudioClient)o;
   Check(client.GetMixFormat(out fmt));Guid session=Guid.NewGuid();Check(client.Initialize(0,0x00080000,1000000,0,fmt,ref session));uint size;Check(client.GetBufferSize(out size));
   iid=typeof(IAudioRenderClient).GUID;Check(client.GetService(ref iid,out o));render=(IAudioRenderClient)o;
   IntPtr data;Check(render.GetBuffer(size,out data));Check(render.ReleaseBuffer(size,2));Check(client.Start());started=true;activated();
   while(!cancel.IsCancellationRequested){uint pad;Check(client.GetCurrentPadding(out pad));if(pad<size){uint frames=size-pad;Check(render.GetBuffer(frames,out data));Check(render.ReleaseBuffer(frames,2));}cancel.WaitHandle.WaitOne(15);}
  }finally{if(started&&client!=null)client.Stop();if(fmt!=IntPtr.Zero)Marshal.FreeCoTaskMem(fmt);Free(render);Free(client);Free(d);Free(e);}
 }
}
