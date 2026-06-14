using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using System.IO;
public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance {
        get;
        private set;
    }

    private string dbPath;
    private int maxSaves = 3;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        dbPath = "URI=file:" + Path.Combine(Application.persistentDataPath, "AmberMyst.db");
        InitialiseDatabase();
    }

    private void InitialiseDatabase()
    {
        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                //had to search online for this, not too well verse in SQLite
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS saves (
                        slot        INTEGER PRIMARY KEY,
                        scene_name  TEXT NOT NULL,
                        checkpoint  INTEGER NOT NULL DEFAULT 0,
                        save_time   TEXT NOT NULL
                    );
                ";
                command.ExecuteNonQuery();
            }
        }
        Debug.Log("[SaveSystem] Database initialised at: " + Application.persistentDataPath);
    }

    //since we have multiple saves need use slots
    public void Save(int slot, string sceneName, int checkpointIndex)
    {
        if (slot < 1 || slot > maxSaves)
        {
            Debug.Log("Warning Exceeded Saves");
            return;
        }

        
    }
}
