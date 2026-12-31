using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GpuSSharp.Types;
using GpuSSharp.Types.Profiles;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using ReactiveUI;

namespace SLimit.Gui.ViewModels;

public partial class FanCurveEditorWindowViewModel : ViewModelBase
{
    [ObservableProperty] private FanCurveViewModel? _currentFanCurve;
    private readonly GpuVendor _selectredGpuVendor;

    public FanCurveEditorWindowViewModel(FanCurveViewModel? fanCurve, GpuVendor selectedGpuVendor)
    {
        _selectredGpuVendor  = selectedGpuVendor;
        _currentFanCurve = fanCurve ?? new FanCurveViewModel(FanCurve.DefaultFanCurve());

        if (_currentFanCurve.BaseFanCurve.CurvePoints.Count < 5)
        {
            var missing = 5 - _currentFanCurve.BaseFanCurve.CurvePoints.Count;
            for (int i = 1; i <= missing; i++)
            {
                CurrentFanCurve?.BaseFanCurve.CurvePoints.Add(new FanCurvePoint(){Temperature=(uint)i*20, FanSpeed = (uint)i*20});
            }

            CurrentFanCurve?.BaseFanCurve.CurvePoints[4].Temperature = 100;
            MessageBoxManager.GetMessageBoxStandard("Error!", $"Fan curve points should be exactly 5, {missing} default points have been added.",
                ButtonEnum.Ok, Icon.Error
            ).ShowAsync();
        }
        
        if (_currentFanCurve.BaseFanCurve.CurvePoints.Count > 5)
        {
            var excess = _currentFanCurve.BaseFanCurve.CurvePoints.Count - 5;
            
            _currentFanCurve.BaseFanCurve.CurvePoints.RemoveRange(_currentFanCurve.BaseFanCurve.CurvePoints.Count-excess, excess);

            CurrentFanCurve?.BaseFanCurve.CurvePoints[4].Temperature = 100;
            MessageBoxManager.GetMessageBoxStandard("Error!", $"Fan curve points should be exactly 5, {excess} points were removed.",
                ButtonEnum.Ok, Icon.Error
            ).ShowAsync();
        }
        
        SaveCurveCommand = ReactiveCommand.Create(() =>
        {
            if (CurrentFanCurve is null)
                return null;

            
            
            CurrentFanCurve?.BaseFanCurve.SanitizePoints();
            CurrentFanCurve?.BaseFanCurve.GenerateGpuTempToFanSpeedMap();
            return CurrentFanCurve;
        });
    }
    
    
    public FanCurveEditorWindowViewModel() : this(null,GpuVendor.Nvidia)
    {
        
    }


    public ReactiveCommand<Unit, FanCurveViewModel?> SaveCurveCommand { get; }

    public void CancelCommand()
    {
        CurrentFanCurve = null;
        SaveCurveCommand.Execute().Subscribe();
    }

    public void AddPointCommand()
    {
        if (CurrentFanCurve?.BaseFanCurve.CurvePoints.Count < 5)
            CurrentFanCurve?.BaseFanCurve.CurvePoints.Add(new FanCurvePoint());
        else
        {
            MessageBoxManager.GetMessageBoxStandard("Error!", "The maximum amount of curve points is 5",
                ButtonEnum.Ok, Icon.Error
            ).ShowAsync();
        }
    }

    public void SaveButtonClicked()
    {
        if (_selectredGpuVendor == GpuVendor.Amd && CurrentFanCurve?.BaseFanCurve.CurvePoints.Count != 5)
        {
            MessageBoxManager.GetMessageBoxStandard("Error!", "AMD GPUs require exactly 5 curve points!",
                ButtonEnum.Ok, Icon.Error
            );
            return;
        }
        SaveCurveCommand.Execute().Subscribe();
    }

    [RelayCommand]
    public async Task RemovePoint(FanCurvePoint? selectedPoint)
    {
        if (selectedPoint is null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Warning","Please select a point to remove",ButtonEnum.Ok,Icon.Warning).ShowAsync();
            return;
        }
        
        CurrentFanCurve?.BaseFanCurve.CurvePoints.Remove(selectedPoint);
    }
}