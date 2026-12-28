using System;
using System.Runtime.InteropServices;

// Called only in the PetMedia process, on the same MTA thread as the GSMTC probe.
sealed class BassMeter : IDisposable {
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Enumerator {}
    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface Devices {
        void Skip();
        void GetDefaultAudioEndpoint(int flow,int role,out Device device);
    }
    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface Device {
        void Activate(ref Guid iid,int context,IntPtr options,[MarshalAs(UnmanagedType.IUnknown)] out object result);
    }
    [ComImport, Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface Client {
        void Initialize(int mode,int flags,long duration,long period,IntPtr format,IntPtr session);
        void Size(); void Latency(); void Padding(); void Supported();
        void GetMixFormat(out IntPtr format);
        void Period(); void Start(); void Stop(); void Reset(); void Event();
        void GetService(ref Guid iid,[MarshalAs(UnmanagedType.IUnknown)] out object result);
    }
    [ComImport, Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface Capture {
        void GetBuffer(out IntPtr data,out int frames,out int flags,IntPtr position,IntPtr clock);
        void ReleaseBuffer(int frames);
        void GetNextPacketSize(out int frames);
    }
    Client client;
    Capture input;
    int channels;
    double fast,slow,a,b;
    float[] samples;
    public void Open(){
        Devices devices=(Devices)new Enumerator();
        Device device=null;
        IntPtr format=IntPtr.Zero;
        try{
            devices.GetDefaultAudioEndpoint(0,1,out device);
            Guid id=typeof(Client).GUID;
            object obj;
            device.Activate(ref id,23,IntPtr.Zero,out obj);
            client=(Client)obj;
            client.GetMixFormat(out format);
            int rate=Marshal.ReadInt32(format,4);
            channels=Marshal.ReadInt16(format,2);
            int tag=(ushort)Marshal.ReadInt16(format);
            if(tag==65534 && Marshal.ReadInt16(format,16)>=22)tag=Marshal.ReadInt32(format,24);
            if(tag!=3 || Marshal.ReadInt16(format,14)!=32 || channels<1 || rate<8000)
                throw new NotSupportedException();
            samples=new float[channels*rate];
            a=1-Math.Exp(-2*Math.PI*155/rate);
            b=1-Math.Exp(-2*Math.PI*38/rate);
            client.Initialize(0,0x20000,2000000,0,format,IntPtr.Zero);
            id=typeof(Capture).GUID;
            client.GetService(ref id,out obj);
            input=(Capture)obj;
            client.Start();
        }finally{
            Marshal.FreeCoTaskMem(format);
            if(device!=null)Marshal.ReleaseComObject(device);
            Marshal.ReleaseComObject(devices);
        }
    }
    public int Read(){
        int n,total=0;
        double energy=0;
        for(int packet=0;packet<32;packet++){
            input.GetNextPacketSize(out n);
            if(n==0)break;
            IntPtr data;int flags;
            input.GetBuffer(out data,out n,out flags,IntPtr.Zero,IntPtr.Zero);
            try{
                total+=n;
                if((flags&2)!=0){fast=slow=0;continue;}
                Marshal.Copy(data,samples,0,n*channels);
                for(int i=0;i<n*channels;i+=channels){
                    double x=samples[i];
                    if(channels>1)x=(x+samples[i+1])*.5;
                    fast+=a*(x-fast);
                    slow+=b*(x-slow);
                    energy+=(fast-slow)*(fast-slow);
                }
            }finally{input.ReleaseBuffer(n);}
        }
        return total==0?0:(int)Math.Min(1000,Math.Sqrt(energy/total)*6000);
    }
    public void Dispose(){
        if(input!=null)Marshal.ReleaseComObject(input);
        if(client!=null)Marshal.ReleaseComObject(client);
        input=null;client=null;samples=null;fast=slow=0;
    }
}
