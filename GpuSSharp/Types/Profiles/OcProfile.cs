using Newtonsoft.Json;

namespace GpuSSharp.Types.Profiles;



public class OcProfile : ICloneable
{
    public string Name { get; set; }
    public GpuClockTune GpuClockTune { get; set; }
    public GpuClockTune MemClockTune { get; set; }
    public int CoreVoltageOffsetMv { get; set; }
    public int MemVoltageOffsetMv { get; set; }
    public uint PowerLimitMw { get; set; }
    
    public string FanCurveName { get; set; }

    

    
    public OcProfile(string name,GpuClockTune gpuClockTune, GpuClockTune memClockTune, uint powerLimitMw, int coreVoltageOffsetMv,int memVoltageOffsetMv, FanCurve? fanCurve)
    {
        Name = name;
        GpuClockTune = gpuClockTune;
        MemClockTune = memClockTune;
        PowerLimitMw = powerLimitMw;
        FanCurveName = fanCurve != null ? fanCurve.Name : "";
        CoreVoltageOffsetMv = coreVoltageOffsetMv;
        MemVoltageOffsetMv = memVoltageOffsetMv;
    }

    [JsonConstructor]
    public OcProfile(string name,GpuClockTune gpuClockTune, GpuClockTune memClockTune, uint powerLimitMw,int coreVoltageOffsetMv,int memVoltageOffsetMv, string fanCurveName)
    {
        Name = name;
        GpuClockTune = gpuClockTune;
        MemClockTune = memClockTune;
        PowerLimitMw = powerLimitMw;
        FanCurveName = fanCurveName;
        CoreVoltageOffsetMv = coreVoltageOffsetMv;
        MemVoltageOffsetMv = memVoltageOffsetMv;
        
    }
    






    public void UpdateProfile(OcProfile newProfile)
    {
        GpuClockTune = newProfile.GpuClockTune;
        MemClockTune = newProfile.MemClockTune;
        CoreVoltageOffsetMv = newProfile.CoreVoltageOffsetMv;
        MemVoltageOffsetMv = newProfile.MemVoltageOffsetMv;
        PowerLimitMw = newProfile.PowerLimitMw;
        FanCurveName = newProfile.FanCurveName;
    }
    
    
    // public bool Apply(GpuViewModel targetGpu)
    // {
    //     try
    //     {
    //         bool success = true;
    //         
    //         
    //         success &= targetGpu.ApplyCoreClockTune(GpuClockTune);
    //         
    //         
    //         success &= targetGpu.ApplyMemClockTune(MemClockTune);
    //
    //         
    //         success &= targetGpu.SetPowerLimit((int)PowerLimitMw);
    //         
    //         if (targetGpu.Capabilities.GpuVoltageOffset)
    //             success &= targetGpu.SetCoreVoltageOffset(CoreVoltageOffsetMv);
    //                 
    //
    //         if (FanCurve != null)
    //             targetGpu.ApplyFanCurve(FanCurve);
    //
    //         Log.Debug("Applying profile: \" {profileName} \" , {status}!",Name,success ? "Success" : "Failure");
    //         return success;
    //     }
    //     catch (SudoPasswordExpiredException)
    //     {
    //         throw;
    //     }
    // }
    

    public string ToJson()
    {
        return JsonConvert.SerializeObject(this);
    }

    public static OcProfile? FromJson(string json)
    {
        return JsonConvert.DeserializeObject<OcProfile>(json);
    }

    public object Clone()
    {
        return new OcProfile(Name,GpuClockTune,MemClockTune,PowerLimitMw,CoreVoltageOffsetMv,MemVoltageOffsetMv,FanCurveName);
    }
}