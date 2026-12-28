using SatelliteFixer.Core;
using UnityEditor;
using UnityEngine;

namespace SatelliteFixer.EditorTools
{
    /// <summary>
    /// Context menu on <see cref="SatelliteRig"/>: rebuilds its part and sensor lists in hierarchy order.
    /// Run it after adding, removing or reordering parts; the order is the parts' network address.
    /// </summary>
    static class SatelliteRigMenu
    {
        [MenuItem("CONTEXT/SatelliteRig/Collect Components and Sensors")]
        static void Collect(MenuCommand command)
        {
            var rig = (SatelliteRig)command.context;
            Undo.RecordObject(rig, "Collect Components and Sensors");
            rig.CollectFromHierarchy();
            EditorUtility.SetDirty(rig);

            foreach (var sensor in rig.Sensors)
            {
                if (sensor.Definition == null || sensor.Model == null)
                    Debug.LogWarning($"Sensor '{sensor.name}' has no definition or model.", sensor);
            }

            Debug.Log($"{rig.name}: {rig.Components.Count} parts, {rig.Sensors.Count} sensors.", rig);
        }
    }
}
