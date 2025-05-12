using System;
using System.IO;
using System.Linq;
using UnityEngine.SceneManagement;

namespace SaveSystem.NewSaveScripts {
    
    /// <summary>
    /// Utility class for backing up the ID's
    /// </summary>
    public static class IDBackupUtility
    {
        // Variables for the file path
        private const string DirectoryPath = "Assets/DeveloperData/IDBackups";        // The file path
        private const string FileName = "IDsBackup.txt";                              // The file name
        
        /// <summary>
        /// Write backup info to a text file whenever a new GUID is generated.
        /// </summary>
        /// <param name="id">The GUID that is saved</param>
        /// <param name="gameObj">The name of the game-object</param>
        /// <param name="scriptName">The name of the script</param>
        public static void BackupID(string id, string gameObj, string scriptName)
        {
#if UNITY_EDITOR    
            
            // The full file path
            var filePath = Path.Combine(DirectoryPath, FileName);   

            // Make sure the directory exists
            if (!Directory.Exists(DirectoryPath))
            {
                // Create the directory if it doesn't exist
                Directory.CreateDirectory(DirectoryPath);
            }

            // Gather backup info
            var sceneName = SceneManager.GetActiveScene().name;                                                           //The name of the scene
            var timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");                                           //The time the GUID was made
            var backupLine = $"{timeStamp} | ID: {id} | Object: {gameObj} | Scene: {sceneName} | Script: {scriptName}";   //The backup line info

            // Append the backup info to the file
            File.AppendAllText(filePath, backupLine + "\r\n");

#endif
        }
        
        /// <summary>
        /// Checks if an ID already exists in the backup file.
        /// </summary>
        /// <param name="id">The ID to check</param>
        /// <returns>True if the ID exists, otherwise false</returns>
        public static bool IsIDInBackups(string id)
        {
            // The full file path
            var filePath = Path.Combine(DirectoryPath, FileName);

            // If the backup file doesn't exist, the ID can't be in it
            if (!File.Exists(filePath))
            {
                return false;
            }

            // Check if the ID exists in the file
            var allLines = File.ReadAllLines(filePath);
            
            // Return true if the ID is found in the file
            return allLines.Any(line => line.Contains($"ID: {id} "));
        }
    }
}