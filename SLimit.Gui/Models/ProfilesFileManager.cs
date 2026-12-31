using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using GpuSSharp.Types;
using GpuSSharp.Types.Profiles;
using Newtonsoft.Json.Linq;
using Serilog;
using SLimit.Gui.JsonConverters;
using SLimit.Gui.ViewModels;

namespace SLimit.Gui.Models;

public static class ProfilesFileManager
{
    private static List<OcProfile>? _loadedProfiles;

    // public ProfilesFileManager(string path)
    // {
    //     _path = path;
    //     LoadProfiles();
    // }

    public static List<OcProfile>? LoadProfiles(string path)
    {
        if (!File.Exists(path))
        {
            Log.Information("Profiles file not found at: {profileFilePath}, it will be created when you save a new profile.",path);
            return null;
        }


        try
        {
            var deserialized = JsonConvert.DeserializeObject<List<OcProfile>>(File.ReadAllText(path),new JsonSerializerSettings(){Converters = { new GpuClockTuneConverter()}});
            if (deserialized == null)
            {
                Log.Warning("Error loading file {profileFilePath}" , path);
                return null;
            }
            
            //disabled because this can only be null if the users opens the new version with an old settings file.
            
            // ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (deserialized.First().GpuClockTune is null || deserialized.First().MemClockTune is null)
                // ReSharper restore ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            {
                Log.Warning("Old Profiles file version detected, starting migration.");
                

                var backupPath = Path.GetDirectoryName(path) + "/profiles.old";
                
                File.Copy(path, backupPath);
                Log.Information("Created profiles file backup at {backupPath}", backupPath);
                
                _loadedProfiles = new();
                
                JArray profiles = JArray.Parse(File.ReadAllText(path));
                foreach (JToken profile in profiles)
                {
                    var name =  (string?)profile["Name"];
                    var coreOffset = (int?)profile["GpuClockOffset"];
                    var memOffset = (int?)profile["MemClockOffset"];
                    var powerLimit = (uint?)profile["PowerLimitMw"];
                    var voltOffCore = (int?)profile["CoreVoltageOffsetMv"];
                    var voltOffMem = (int?)profile["MemVoltageOffsetMv"];
                    var fanCurve = (string?)profile["FanCurveName"];

                    
                    
                    if (name is null || coreOffset is null || memOffset is null || powerLimit is null || fanCurve is null)
                    {
                        Log.Warning("Migration failed! Profiles file is corrupt. Ignoring.");
                        return null;
                    }
                        
                    _loadedProfiles.Add(new OcProfile(name,new GpuClockTune.Offset((int)coreOffset,GpuPState.GpuPstate0),
                                                    new GpuClockTune.Offset((int)memOffset,GpuPState.GpuPstate0),(uint)powerLimit,voltOffCore ?? 0, voltOffMem ?? 0,fanCurve));

                }
                UpdateProfilesFile(_loadedProfiles,path);
                Log.Information("Profiles file successfully migrated.");
                return _loadedProfiles;
            }
            
            _loadedProfiles = deserialized;
            Log.Information("Successfully loaded {profileFilePath}",path);
        }
        catch (ArgumentNullException ex)
        {
            Log.Warning("Error loading file {profileFilePath} :\n {exceptionMsg}",path, ex);
        }
        catch (JsonException ex)
        {
            Log.Warning("Invalid {profileFilePath} file:\n" , ex);
            
        }

        return _loadedProfiles;
    }
    
    // private void CheckAndConvertLegacyOcProfilesJson()
    // {
    //     var migrationRequired = false;
    //     foreach (var p in OcProfilesList)
    //     {
    //         
    //         //disabled because this can only be null if the users opens the new version with an old settings file.
    //         
    //         
    //         // ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
    //         if (p.GpuClockTune is null || p.MemClockTune is null)
    //             // ReSharper restore ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
    //         {
    //             migrationRequired = true;
    //             break;
    //         }
    //     }
    //
    //     if (!migrationRequired)
    //         return;
    //     
    //     //try migration
    //     
    // }
    
    // public async Task LoadProfilesAsync()
    // {
    //     if (!File.Exists(_path))
    //     {
    //         Console.WriteLine("File not found: " + _path + ", it will be created when you save a new profile.");
    //         return;
    //     }
    //
    //     try
    //     {
    //         var deserialized = JsonConvert.DeserializeObject<ObservableCollection<OcProfile>>(await File.ReadAllTextAsync(_path));
    //         if (deserialized == null)
    //         {
    //             Console.WriteLine("Error loading file " + _path);
    //             return;
    //         }
    //         
    //         LoadedProfiles = deserialized;
    //         Console.WriteLine("Successfully loaded "+_path);
    //     }
    //     catch (ArgumentNullException ex)
    //     {
    //         Console.WriteLine("Error loading file " + _path + ":\n" + ex);
    //     }
    //     catch (JsonException ex)
    //     {
    //         Console.WriteLine("Invalid "+ _path + " file:\n" + ex);
    //         
    //     }
    // }
    
    public static async Task UpdateProfilesFileAsync(IEnumerable<OcProfile> profiles, string path)
    {
        await File.WriteAllTextAsync(path, JsonConvert.SerializeObject(profiles, Formatting.Indented));
    }

    
    
    private static void UpdateProfilesFile(IEnumerable<OcProfile> profiles, string path)
    {
        File.WriteAllText(path, JsonConvert.SerializeObject(profiles, Formatting.Indented));
    }
}