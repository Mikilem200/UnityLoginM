using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using TMPro;
using UnityEngine.SceneManagement;

public class DataMana : MonoBehaviour
{
    [SerializeField] TMPro.TMP_InputField userName;
    [SerializeField] TMPro.TMP_InputField userPass;
    [SerializeField] TMPro.TMP_Text wrong;
    [SerializeField] TMPro.TMP_Text wrong2;
    private string user;
    private string pass;
    private int prevScene;

    private void Start()
    {
        wrong.gameObject.SetActive(false);
        wrong2.gameObject.SetActive(false);
    }

    private IDbConnection createBase() //1
    {
        string dbUri = "URI=file:" + Application.dataPath + "/MiBase.sqlite";
        IDbConnection dbConnection = new SqliteConnection(dbUri);
        dbConnection.Open();

        IDbCommand dbCommandCreateTable = dbConnection.CreateCommand();
        dbCommandCreateTable.CommandText = "CREATE TABLE IF NOT EXISTS UserData (UserID INTEGER PRIMARY KEY AUTOINCREMENT, Username VARCHAR UNIQUE NOT NULL, Password VARCHAR NOT NULL CHECK (LENGTH(TRIM(Password)) >= 8))";
        dbCommandCreateTable.ExecuteReader();

        return dbConnection;
    }

    private void getInfo()
    {
        user = userName.text;
        pass = userPass.text;
    }

    public void revisLogi()
    {
        getInfo();
        IDbConnection dbConnection = createBase();
        IDbCommand dbCommandRevisar = dbConnection.CreateCommand();
        dbCommandRevisar.CommandText = "SELECT Username, Password FROM UserData";
        IDataReader read = dbCommandRevisar.ExecuteReader();

        bool eonoe = false;

        while (read.Read())
        {
            if (read.GetString(0) == user && read.GetString(1) == pass)
            {
                eonoe = true;
            }
        }


        read.Close();
        dbConnection.Close();

        if (eonoe == false)
        {
            wrong.gameObject.SetActive(true);
            wrong2.gameObject.SetActive(true);
        } else
        {
            SceneManager.LoadScene(3);
        }

    }

    public void revisRegi()
    {
        getInfo() ;
        IDbConnection dbConnection = createBase();
        IDbCommand dbCommandRevisar = dbConnection.CreateCommand();
        dbCommandRevisar.CommandText = "SELECT Username FROM UserData";
        IDataReader read = dbCommandRevisar.ExecuteReader();

        bool eonoe = false;

        while (read.Read())
        {
            if (read.GetString(0) == user)
            {
                eonoe = true;
            }
        }
        read.Close();
        dbConnection.Close();

        if (eonoe == true)
        {
            wrong.gameObject.SetActive(true);
            wrong2.gameObject.SetActive(true);
        }
        else
        {
            getInfo();
            createUser(user, pass);
            SceneManager.LoadScene(2);
        }

    }

    private void createUser(string user, string pass)
    {
        IDbConnection dbConnection = createBase();
        IDbCommand dbCommandInsertValue = dbConnection.CreateCommand();
        dbCommandInsertValue.CommandText = "INSERT INTO UserData (Username, Password) VALUES ('" + user + "', '" + pass + "')";
        dbCommandInsertValue.ExecuteNonQuery();

        dbConnection.Close();
    }
}

