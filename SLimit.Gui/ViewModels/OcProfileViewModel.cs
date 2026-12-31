using System;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using GpuSSharp.Types;
using GpuSSharp.Types.Profiles;
using Newtonsoft.Json;
using Serilog;
using SLimit.Gui.Models.Exceptions;

namespace SLimit.Gui.ViewModels;

public partial class OcProfileViewModel : ObservableObject
{
    private readonly OcProfile _profile;
    public OcProfile Profile => _profile;
    
    #region model properties
    public string Name
    {
        get => _profile.Name;
        set => SetProperty(_profile.Name, value, _profile, (p, v) => p.Name = v);
    }
    
    public GpuClockTune GpuClockTune
    {
        get => _profile.GpuClockTune;
        set => SetProperty(_profile.GpuClockTune, value, _profile, (p, v) => p.GpuClockTune = v);
    }
    
    public GpuClockTune MemClockTune
    {
        get => _profile.MemClockTune;
        set => SetProperty(_profile.MemClockTune, value, _profile, (p, v) => p.MemClockTune = v);
    }    
    public uint PowerLimitMw
    {
        get => _profile.PowerLimitMw;
        set => SetProperty(_profile.PowerLimitMw, value, _profile, (p, v) => p.PowerLimitMw = v);
    }
    public string FanCurveName
    {
        get => _profile.FanCurveName;
        set => SetProperty(_profile.FanCurveName, value, _profile, (p, v) => p.FanCurveName = v);
    }
    public int CoreVoltageOffsetMv
    {
        get => _profile.CoreVoltageOffsetMv;
        set => SetProperty(_profile.CoreVoltageOffsetMv, value, _profile, (p, v) => p.CoreVoltageOffsetMv = v);
    }
    public int MemVoltageOffsetMv
    {
        get => _profile.MemVoltageOffsetMv;
        set => SetProperty(_profile.MemVoltageOffsetMv, value, _profile, (p, v) => p.MemVoltageOffsetMv = v);
    }
    
    #endregion
    
    [JsonIgnore]
    public FanCurve? FanCurve => String.IsNullOrEmpty(FanCurveName) ? null : MainWindowViewModel.FanCurvesList.First(x => x.Name == FanCurveName).BaseFanCurve;

    
    public OcProfileViewModel(OcProfile ocProfile)
    {
        _profile = ocProfile;
    }
    
    public OcProfileViewModel(string name,GpuClockTune gpuClockTune, GpuClockTune memClockTune, uint powerLimitMw, int coreVoltageOffsetMv,int memVoltageOffsetMv, FanCurve? fanCurve) 
        : this(new OcProfile(name, gpuClockTune, memClockTune, powerLimitMw, coreVoltageOffsetMv, memVoltageOffsetMv, fanCurve))
    { }

    public bool Apply(GpuViewModel target)
    {
        try
        {
            bool success = true;


            success &= target.ApplyCoreClockTune(GpuClockTune);


            success &= target.ApplyMemClockTune(MemClockTune);


            success &= target.SetPowerLimit((int)PowerLimitMw);

            if (target.Capabilities.GpuVoltageOffset)
                success &= target.SetCoreVoltageOffset(CoreVoltageOffsetMv);


            if (FanCurve != null)
                target.ApplyFanCurve(FanCurve);

            Log.Debug("Applying profile: \" {profileName} \" , {status}!", Name, success ? "Success" : "Failure");
            return success;
        }
        catch (Exception ex)
        {
            Log.Error("Error while applying profile: {exMsg}",ex);
            return false;
        }
    }
    
    public void UpdateProfile(OcProfileViewModel newProfile)
    {
         GpuClockTune = newProfile.GpuClockTune;
         MemClockTune = newProfile.MemClockTune;
         CoreVoltageOffsetMv = newProfile.CoreVoltageOffsetMv;
         MemVoltageOffsetMv = newProfile.MemVoltageOffsetMv;
         PowerLimitMw = newProfile.PowerLimitMw;
         FanCurveName = newProfile.FanCurveName;
    }

    public string ToJson()
    {
        return _profile.ToJson();
    }
    public object Clone()
    {
        return new OcProfileViewModel(Name,GpuClockTune,MemClockTune,PowerLimitMw,CoreVoltageOffsetMv,MemVoltageOffsetMv,FanCurve);
    }
}