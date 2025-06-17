using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FileHandler : MonoBehaviour
{
    // File Paths
    string dataFilePath;
    string highscoreFilePath;

    // Data Representation
    Vector3 trackingOriginOffset;
    Quaternion trackingOriginRotationOffset;
    Quaternion controllerForwardRotationOffset;
    float uiHight;
    float backRestForwardValue;
    float backRestBackwardValue;
    bool dataNotRead = true;
    bool hasNewTrackingData = false;
    bool hasNewBackrestData = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create Directory
        string directoryPath = Application.persistentDataPath + "/Data/";
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        // Create Data File Path
        dataFilePath = directoryPath + "CalibrationData.txt";

        // Create Highscore File
        highscoreFilePath = directoryPath + "HighScoreData.txt";
        if (!File.Exists(highscoreFilePath))
        {
            FileStream file = File.Create(highscoreFilePath);
            file.Close();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnDestroy()
    {
        if (hasNewTrackingData || hasNewBackrestData)
        {
            WriteData();
        }
    }

    void ReadData()
    {
        float x, y, z, w;
        TextReader dataReader = new StreamReader(dataFilePath);
        
        x = float.Parse(dataReader.ReadLine());
        y = float.Parse(dataReader.ReadLine());
        z = float.Parse(dataReader.ReadLine());
        trackingOriginOffset = new(x, y , z);

        x = float.Parse(dataReader.ReadLine());
        y = float.Parse(dataReader.ReadLine());
        z = float.Parse(dataReader.ReadLine());
        w = float.Parse(dataReader.ReadLine());
        trackingOriginRotationOffset = new Quaternion(x, y, z, w);

        x = float.Parse(dataReader.ReadLine());
        y = float.Parse(dataReader.ReadLine());
        z = float.Parse(dataReader.ReadLine());
        w = float.Parse(dataReader.ReadLine());
        controllerForwardRotationOffset = new Quaternion(x, y, z, w);

        uiHight = float.Parse(dataReader.ReadLine());

        backRestForwardValue = float.Parse(dataReader.ReadLine());

        backRestBackwardValue = float.Parse(dataReader.ReadLine());

        dataReader.Close();
        dataNotRead = false;
    }

    void WriteData()
    {
        // Delete Old Data
        File.Delete(dataFilePath);

        // Save New Data
        FileStream file = File.Create(dataFilePath);
        file.Close();
        TextWriter writer = new StreamWriter(dataFilePath);

        writer.WriteLine(trackingOriginOffset.x);
        writer.WriteLine(trackingOriginOffset.y);
        writer.WriteLine(trackingOriginOffset.z);

        writer.WriteLine(trackingOriginRotationOffset.x);
        writer.WriteLine(trackingOriginRotationOffset.y);
        writer.WriteLine(trackingOriginRotationOffset.z);
        writer.WriteLine(trackingOriginRotationOffset.w);

        writer.WriteLine(controllerForwardRotationOffset.x);
        writer.WriteLine(controllerForwardRotationOffset.y);
        writer.WriteLine(controllerForwardRotationOffset.z);
        writer.WriteLine(controllerForwardRotationOffset.w);

        writer.WriteLine(uiHight);

        writer.WriteLine(backRestForwardValue);

        writer.WriteLine(backRestBackwardValue);

        writer.Close();
    }

    public Vector3 GetTrackingOriginOffset()
    {
        if (dataNotRead)
        {
            ReadData();
        }
        return trackingOriginOffset;
    }

    public Quaternion GetTrackingOriginRotationOffset()
    {
        if (dataNotRead)
        {
            ReadData();
        }
        return trackingOriginRotationOffset;
    }

    public Quaternion GetControllerDirectionRotationOffset()
    {
        if (dataNotRead)
        {
            ReadData();
        }
        return controllerForwardRotationOffset;
    }

    public float GetUIHight()
    {
        if (dataNotRead)
        {
            ReadData();
        }
        return uiHight;
    }

    public (float, float) GetForwardAndBackwardValues()
    {
        if (dataNotRead)
        {
            ReadData();
        }
        return (backRestForwardValue, backRestBackwardValue);
    }

    public void SaveTrackingData(Vector3 offset, Quaternion offsetRotation, Quaternion directionRotationOffset, float uiHight)
    {
        trackingOriginOffset = offset;
        trackingOriginRotationOffset = offsetRotation;
        controllerForwardRotationOffset = directionRotationOffset;
        this.uiHight = uiHight;
        hasNewTrackingData = true;
    }

    public void SaveBackrestData(float forwardValue, float backwardValue)
    {
        backRestForwardValue = forwardValue;
        backRestBackwardValue = backwardValue;
        hasNewBackrestData = true;
    }

    public SortedList<float, (string,string)> GetHighscores()
    {
        SortedList<float, (string, string)> highscoreEntries = new SortedList<float, (string, string)>();
        TextReader highscoreReader = new StreamReader(highscoreFilePath);
        while (highscoreReader.ReadLine() == "_")
        {
            string date = highscoreReader.ReadLine();
            float time = float.Parse(highscoreReader.ReadLine());
            string name = highscoreReader.ReadLine();
            if (!highscoreEntries.ContainsKey(time))
            {
                highscoreEntries.Add(time, (name, date));
            }
        }
        highscoreReader.Close();
        return highscoreEntries;
    }

    public void WriteHighscore(string[] message)
    {
        File.AppendAllLines(highscoreFilePath, message);
    }
}
