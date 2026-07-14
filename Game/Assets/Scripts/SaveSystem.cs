using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using System.IO;
using System.Collections.Generic;
public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance {
        get;
        private set;
    }

    private string dbPath;
    //private int maxSaves = 3;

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
        
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS progress (
                        level_name  TEXT PRIMARY KEY,
                        is_cleared  INTEGER NOT NULL DEFAULT 0
                    );
                ";
                command.ExecuteNonQuery();
            }
        }

        Debug.Log("[SaveSystem] Database initialised at: " + Application.persistentDataPath);
    }

    public void MarkLevelCleared(string levelName)
    {
        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    INSERT OR REPLACE INTO progress (level_name, is_cleared)
                    VALUES (@level, 1);
                ";
                command.Parameters.AddWithValue("@level", levelName);
                command.ExecuteNonQuery();
            }
        }

        Debug.Log($"[SaveSystem] Level Cleared: {levelName}!");
    }

    public bool IsLevelCleared(string levelName)
    {
        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT is_cleared FROM progress WHERE level_name = @level;";
                command.Parameters.AddWithValue("@level", levelName);

                using (IDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return reader.GetInt32(0) == 1;
                    }
                }
            }
        }
        return false;
    }

    public List<string> GetAllLevelsCleared()
    {
        List<string> cleared = new List<string>();

        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT level_name FROM progress WHERE is_cleared = 1;";

                using (IDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cleared.Add(reader.GetString(0));
                    }
                }
            }
        }

        return cleared;
    }

    //since we have multiple saves need use slots
    /*
    public void Save(int slot, string sceneName, int checkpointIndex)
    {
        if (slot < 1 || slot > maxSaves)
        {
            Debug.Log("Warning Exceeded Saves");
            return;
        }

        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    INSERT OR REPLACE INTO saves (slot, scene_name, checkpoint, save_time)
                    VALUES (@slot, @scene, @checkpoint, @time);
                ";
                command.Parameters.AddWithValue("@slot", slot);
                command.Parameters.AddWithValue("@scene", sceneName);
                command.Parameters.AddWithValue("@checkpoint", checkpointIndex);
                command.Parameters.AddWithValue("@time", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                command.ExecuteNonQuery();
            }
        }
        Debug.Log("[SaveSystem] Save Slot used");
    }

    //fix this use a parent class, both Load Saves and getAllSaves have similar behavior e.g. opening the connection
    //pulling the data reuesting and pushing a command. Delete also.
    public SaveData Load(int slot)
    {
        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT * FROM saves WHERE slot = @slot;";
                command.Parameters.AddWithValue("@slot", slot);

                using (IDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new SaveData 
                        {
                            slot = reader.GetInt32(0),
                            sceneName = reader.GetString(1),
                            checkpoint = reader.GetInt32(2),
                            saveTime = reader.GetString(3)
                        };
                    }
                }
            }
        }
        Debug.Log("[SaveSystem] No Save found");
        return null;
    }

    public SaveData[] getAllSaves()
    {
        SaveData[] saves = new SaveData[maxSaves];

        using(var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT * FROM saves ORDER BY slot;";

                using (IDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int slot = reader.GetInt32(0) - 1;
                        saves[slot] = new SaveData
                        {
                            slot = reader.GetInt32(0),
                            sceneName = reader.GetString(1),
                            checkpoint = reader.GetInt32(2),
                            saveTime = reader.GetString(3)
                        };
                    }
                }
            }
        }
        return saves;
    }

    public void deleteSave(int slot)
    {
        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM saves WHERE slot = @slot;";
                command.Parameters.AddWithValue("@slot", slot);
                command.ExecuteNonQuery();
            }
        }

        Debug.Log("[SaveSystem] Deleted Save");
    }
    */
}

