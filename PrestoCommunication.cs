using Presto.Cloud.ApiClient;
using Presto.Cloud.JsonModel;
using System.Reflection;

namespace Presto.Cloud.Client.MassiveInsertion;

internal class PrestoCommunication
{
  private const int MaxComInsertions = 1000;

  CommandLineOptions? m_Options = null;

  public PrestoCommunication(CommandLineOptions options)
  {
    m_Options = options;
  }

  public void CallsExecution()
  {
    string strMethodName = MethodBase.GetCurrentMethod()!.Name;
    string strError = "";
      
    Utils.PrintInfoFormated(strMethodName);
      
    string timeStamp = DateTime.Now.Ticks.ToString();
    string strProjectName = "Nueva Obra " + timeStamp + ".Presto";

    if (CreateProject(m_Options!, strProjectName) == false)
    {
      Console.WriteLine("¡¡¡¡Error creando obra!!!!(" + strProjectName + ")" + Environment.NewLine);

      return;
    } 

    PrestoClientApiUser user = new PrestoClientApiUser(m_Options!.Server);

    ResponseValue responseValue = user.Login(m_Options.User, m_Options.Password, m_Options.ServerInstance);

    if (responseValue == ResponseValue.Ok)
    {
      PrestoClientApiProject project = new PrestoClientApiProject(user);

      responseValue = project.Open(strProjectName);

      if (responseValue == ResponseValue.Ok)
      {                                
        PrestoClientApiDataBaseOp dataBaseOp = new PrestoClientApiDataBaseOp(project);

        DataBaseOpInsert dataBaseOpInsert = new DataBaseOpInsert("Conceptos");

        for (int i = 0; i < MaxComInsertions; i++)
        {
          DataBaseOpInsertRow dataBaseOpInsertRow = new DataBaseOpInsertRow();
                             
          dataBaseOpInsertRow.AddFieldValue(new DataBaseOpFieldValue("Código" , "Code " + i));
          dataBaseOpInsertRow.AddFieldValue(new DataBaseOpFieldValue("Resumen", "Resumen " + i));
          dataBaseOpInsertRow.AddFieldValue(new DataBaseOpFieldValue("Nat"    , 5));

          dataBaseOpInsert.SetRow(dataBaseOpInsertRow);
        }  
          
        dataBaseOp.InsertRecord(dataBaseOpInsert);

        project.Close();
      }   
      else
      {
        strError = "Project Open Error -> " + project.m_strJsonResponse;
      }          

      user.Logout();
    }
    else
    {
      strError = "Login Error -> " + user.m_strJsonResponse;
    }

    Utils.PrintErrorFormated(strMethodName, strError);
  }     
  
  private bool CreateProject(CommandLineOptions options, string strProjectName)
  {
    bool bResponse = false;

    PrestoClientApiUser User = new PrestoClientApiUser(options.Server);

    ResponseValue responseValue = User.Login(options.User, options.Password, options.ServerInstance);

    if (responseValue == ResponseValue.Ok)
    {
      PrestoClientApiCom Com = new PrestoClientApiCom(User);

      bResponse = Com.New(strProjectName) == 0; 

      Com.Close(); 

      User.Logout(); 
    }

    return bResponse;
  }
}
