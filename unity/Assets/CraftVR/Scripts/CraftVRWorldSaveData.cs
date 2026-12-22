using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Serializable data for CraftVR-created blocks in one local world.</summary>
[Serializable]
public class CraftVRWorldSaveData
{
    public int formatVersion = 1;
    public List<CraftVRBlockSaveRecord> blocks = new List<CraftVRBlockSaveRecord>();
}

[Serializable]
public class CraftVRBlockSaveRecord
{
    public string prefabKey;
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;
}
