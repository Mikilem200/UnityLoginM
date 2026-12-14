using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using TMPro;

public class DataMana : MonoBehaviour
{
    [SerializeField] TMPro.TMP_InputField userName;
    [SerializeField] TMPro.TMP_InputField userPass;
    private string user;
    private string pass;


    private IDbConnection createBase()
    {
        string dbUri = "URI=file:" + Application.dataPath + "/MiBase.sqlite";
        IDbConnection dbConnection = new SqliteConnection(dbUri);
        dbConnection.Open();

        IDbCommand dbCommandCreateTable = dbConnection.CreateCommand();
        dbCommandCreateTable.CommandText = "CREATE TABLE IF NOT EXISTS UserData (UserID INTEGER AUTO_INCREMENT PRIMARY KEY Username VARCHAR UNIQUE NOT NULL Password VARCHAR NOT NULL (LENGTH(TRIM(Password)) >= 8))";
        dbCommandCreateTable.ExecuteReader();

        return dbConnection;
    }

    public void getInfo()
    {
        user = userName.text;
        pass = userPass.text;
        createUser(user, pass);
    }

    public void revisRegi()
    {

    }

    private void createUser(string user, string pass)
    {
        IDbConnection dbConnection = createBase();
        IDbCommand dbCommandInsertValue = dbConnection.CreateCommand();
        dbCommandInsertValue.CommandText = "INSERT INTO UserData (Username, Password) VALUES (" + user + ", " + pass + ")";
        dbCommandInsertValue.ExecuteNonQuery();

        dbConnection.Close();
    }
}

