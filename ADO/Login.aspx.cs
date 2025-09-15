using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADO
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            /*
             * What is ADO.net?
             * ADO.net is a Data Access Technology.
             * To communicate with database.
             * 
             * what is database?
             * Representing collection of data in table format.
             * What is table?
             * Representing data in the form of rows and columns 
             * why database
             * To store user information for future access.
             * 
             * An application can be divided into 2 parts
             * 1)Front end part
             * 2)Back end part
             * 
             * Front end:
             * This part of application will accept input from the user 
             * as well as it will display output to the user.
             * End user is directly interacting with the front end part.
             * Front end part of the application can be developed by front end
             * technologies called asp.net...
             * 
             * Backend part:
             * This part off the application will store the user information.
             * to develop backend part of the application we have to use
             * backend technologies like SQL server,oracle,mysql,ms access....
             * These backend technologies are called RDBMS.
             * To allow the communication between front end and backend we do required a 
             * middle man called Data Access Object.
             * 
             * Data Access Objects:
             * Data Access object allow the communication between front end and backend.
             * .Net data acess object ADO.NET
             * java data access object JDBC
             * 
             * frontend 
             * part     ========> data access object ====>backend part
             * 
             * .NET==============>ADO.NET================>SQL SERVER
             * 
             * JAVA===========>JDBC ============>      ORACLE
             * 
             * ADO.NET is .net DataAccess Technology which was introduced
             * in .net framework 1.0.
             * whereas a.net application wants to commuicate databse it 
             * has to take the help of ADO.net.
             * ADO.NET is a mediater between .net application and database.
             * 
             * Database Architectures:
             * The style how the frontend part of the application will communicate with
             * backend part of the application will be representing by 
             * data access architecture.
             * These data access architectures are of two types:
             * 1)Connected oritented architecture.
             * 2)Disconnected oriented architecure.
             * 
             * Connected Oriented Architecture.
             * In Connected oriented architecure client application will 
             * perform database operations on central database directly.
             * Before performing data base operation connection has to open explicitly
             * to central database as well as after completion of the database
             * operation connection has to close explicitly.
             * In this architecure programmer has to write the code to open the 
             * connection as well as close the connection.
             * 
             * Client application
             * uid username password  connection is open
             *                         select * from users
             * 1   abc      123      ======================>  central database
             *                          closing connection
             * 2   xyz      456
             * 
             * 
             * Advantage:
             * accessing data will be faster.
             * 
             * Disadvantage:
             * it increases network traffic.
             * Burden on databse servers.
             * Explicitly programmer has to write the code to  open the
             * connection as well as to close the connection.
             * 
             * Disconnected oriented Architecture:
             * In this architecture client application will not perform all the
             * data base operation on central data base insead of that it will 
             * depend on local database.
             * Central database will be part of the the remote machine but local
             * database will be part of client machine.
             * 
             * Whenever client required   some data it will fetch from the databse will
             * fill into local data base then only we can bind the data from local databse 
             * to client application.
             * 
             * if we want to perform any modifications like ,update,insert
             * delete,select .
             * In this architecure we will perform on local database 
             * which will reflect to central database directly(internally)..
             * 
             * In this architecture programmer does not require to open the connection explicitly 
             * as well as no need to write any code to close the connection
             * This will happen internally automatically.
             * 
             * Advantages:
             * It reduce network traffic
             * Reduce the burden on database server 
             * which improves the performance
             * of the application.
             * No need to write the code to open or 
             * to close the connection.
             * 
             * Drawbacks:
             * Accessing the data will be slow.
             * In this architecure local database object is creating with in the client
             * machine which consumes client machine memory
             * which effects the performance of client application.
             * 
             * Evalution of ADO.NET:
             * Before .net  under microsoft family we have 
             * 3 popular teechnologies they are 
             * 1)VB
             * 2)VC++
             * 3)ASP
             * for these technologies microsoft has introduced data access objects
             * like below.
             * 1)DAO
             * 2)RDO
             * 3)ADO.
             * 
             * All of them supports only connected oriented 1
             * architecure.
             * Due to that reason while introductin .net by microsoft 
             * which will support both architecures:
             * 1)connected oriented 
             * 2)disconnected  oriented
             * 
             * Finally ADO.NET will depend on two components.
             * 1)Data provider
             * 2)Data set.
             * 
             * 1)Data Provider:
             * is responsible for two things.
             * 1)providing the connection to central database.
             * 2)selectin SQL commands(select,insert,update...)
             * 3)fetching the sql command result supplying to client
             * application on filling into local database.
             * 
             * To communicate various database microsoft is providing 
             * various dataprovider base class liberaries.
             * using System.Data.SqlClinet;
             * using System.Data.Oracle;0
             * using System.Data.Odbc;
             * 
             * In every data provider base class lirbary to full fill 
             * microsoft has provided 4 predefined classes
             * 1)SqlConnection
             * 2)SqlCommand
             * 3)SqlReader
             * 4)SqlDataAdapter.
             * 
             * Whenever we want to use data provider we have to create
             * 4 objects they are
             * 1)connection object
             * 2)command object
             * 3)Datareader object
             * 4)Dataadapter object.
             * 
             * Connection object:
             * How to create connection object:
             * SqlConnection con=new SqlConnection();
             * How to open a connection to central database
             * con.open();
             * Open():IT is predefined member method for SQlConnection class.
             * This method will open the connection to central database.
             * 
             * How to close the connection:
             * con.Close();
             * 
             * Command Object:
             * How to create command object.
             * SqlCommand cmd=new SqlCOmmand();
             * using command object we can execute the sql command with in
             * sql server database.
             * 
             * Data Reader object:
             * How to create data reader object:
             * SqlDataReader dr=cmd.ExecuteReader();
             * here cmd is a sql command object where are ExecuteReader is a method.
             * using data reader object we can fetch the sql command object
             * execution results and we can supply to client 
             * application.
             * 
             * Data Adapter object:
             * How to create Data adapter object:
             * SqlDataAdapter da=new SqlDataAdapter();
             * using data adapter we can fetch the sql command object
             * execution result and forwarding towards to client application 
             * then filling into local database.
             * Dataadapter will be acting as a mediater between actual databse 
             * and local database
             * 
             * local db===>dataadapter===>central db
             * 
             * Dataset:
             * Dataset is nothing but local databse which we will use only in
             * disconnected oriented architecure to store the fetched data 
             * from central database.
             * 
             * how to create local database?
             * DataSet ds=new DataSet();
             * DataSet object will contain collection of tables.
             * DataSet will create internally in XML format.
             * 
             * Dataset : It is a predefined class which is part of system
             * data BCL and it is not part of any data provider.
             * 
             * What are the components we will use in connected oriented architercure?
             * Data Provider:
             * Connection object
             * Command Object
             * Data Reader object
             * 
             * What are the components we required to use disconnected 
             * oriented architecure?
             * 1)Data Provider:
             * Connection object
             * Command Object
             * Data Adapter object.
             * 2)Data Set:
             * step by step process to communicate sql server by using
             * dicconnected oriented architecure.
             * 
             * 
             * 
             * 
             */

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //lblduser.Text="Your name is "+txtUsername.Text;
            //lbldpwd.Text="Your Password is "+txtpass.Text;
            SqlConnection con = new SqlConnection
                ("Server=.;Database=NewStudentDB;Trusted_Connection=true");
            //("Data Source=LAPTOP-OPTB7RJV;Initial Catalog=NewStudentDB;Trusted_Connection=true");
            //Server=localhost\MSSQLSERVER06;Database=master;Trusted_Connection=True;
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into Users values" +
                "('" + txtUsername.Text + "','" + txtpass.Text + "')", con);
            cmd.ExecuteNonQuery();
            txtUsername.Text = "";
            txtpass.Text = "";
            con.Close();
        }
    }
}