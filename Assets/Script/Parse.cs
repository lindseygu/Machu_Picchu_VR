using UnityEngine;
using System.Collections.Generic;

public class Parse : MonoBehaviour
{
    public TextAsset file;
    public float checkpointRadius = 9.144f;
    private List<GameObject> checkpointObjects = new List<GameObject>();

    void Start()
    {
        List<Vector3> positions = ParseFile();
        for (int i = 0; i < positions.Count; i++)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "Checkpoint_" + (i + 1);
            sphere.transform.position = positions[i];
            sphere.transform.localScale = Vector3.one * checkpointRadius * 2f;

            Renderer r = sphere.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetFloat("_Surface", 1);
            mat.SetFloat("_Blend", 0);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_SURFACE_TYPE_OPAQUE");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            mat.color = new Color(0.5f, 0.8f, 1f, 0.5f);
            r.material = mat;

            Destroy(sphere.GetComponent<Collider>());

            checkpointObjects.Add(sphere);
            CheckpointManager.Instance.RegisterCheckpoint(sphere);
        }
    }

    List<Vector3> ParseFile()
    {
        float ScaleFactor = 1.0f / 39.37f;
        List<Vector3> positions = new List<Vector3>();
        string content = file.ToString();
        string[] lines = content.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            string[] coords = lines[i].Split(new char[] { ' ', '\t' },
                System.StringSplitOptions.RemoveEmptyEntries);
            Vector3 pos = new Vector3(
                float.Parse(coords[0]),
                float.Parse(coords[1]),
                float.Parse(coords[2]));
            positions.Add(pos * ScaleFactor);
        }
        return positions;
    }

    public Vector3 GetCheckpointPosition(int index)
    {
        if (index >= 0 && index < checkpointObjects.Count)
            return checkpointObjects[index].transform.position;
        return Vector3.zero;
    }

    public int GetCheckpointCount()
    {
        return checkpointObjects.Count;
    }

}


