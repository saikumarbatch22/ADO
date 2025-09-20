using System;
using System.Collections.Generic;
using System.Data;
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
            //why sql connection 
            if (!IsPostBack)
            {
                BindGrid();
            }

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
             *step1:  Importing Data Provider
             *using System.Data.SqlClient;
             *using System.Data;
             *
             *step2:declaring connection string
             *string cs="Server=.;DataBase=MyDatabase;
             *Trusted_Connection=true or uid=sa;password=123;"
             *1)Server:
             *we have give the machine name to which server we are connecting.
             *2)Database:
             *Here we have to initialize the database name which
             *we are going to communicate.
             *uid:here we have to initalize the user id of the sql server.
             *pwd:here we have to initalize the password if the sql
             *server
             *
             *Step3:Creating connection object
             *sqlConnection con=new SqlConnection(cs);
             *here cs is connection string which is from step 2.
             *
             *step4:Defining command object by initalizing the 
             *SQlCommand string.
             *SQlCOmmand cmd=new SqlCommand("select * from emp",con);
             *
             *step5:creating local database:
             *DataSet ds=new DataSet();
             *step6:creating data adapter for object by initializing command object
             *SqlDAtaAdapter da=new SQlDataAdapter(cmd);
             *step7://fillinf the fetched data into local database
             *da.fill(ds,"Employee");
             *step8:According to requirement we will perform the
             *operation on local database.
             *1)Inserting the record from user interface to localdatabase.
             *2)modifying the record in local database from user interface.
             *3)removing the record in local db from user interface.
             *4)if the requirement is only displaying binding the data from
             *local database to user interface.
             *
             *Step by Step process of sql server data base using
             *connected oriented.
             *step1:implementing data provider.
             *using System.Data.SqlClient;
             *step2:declaring connection string.
             *string cs="server=.;database=Mydatabase;uid=sa;pwd=abc;
             *step3:creating connection object
             *sqlconnection con=new Sqlconnection(cs);
             *step4:opening connection
             *con.open();
             *step5:creating command object
             *sqlcommand cmd=new Sqlcommand("select * from emp",con);
             *step6:creating data reader object
             *sqldatareader dr=cmd.executereader();
             *step7:
             *bindingg data from data reader object to client application
             *user interface
             *step8:
             *closing the connection:
             *con.close();
             *
             *
             *
             * 
             * 
             * 
             * 
             * 
             * 
             */

        }

        private void BindGrid()
        {
            /*
             * Grid View Control is one of the data bound control.
             * using this control we display the data in rows
             * and columns format.
             * Whenever we want to display the data in rows and columns 
             * format with in the page then we can use
             * gridview control.
             * Grid View Control got so many events 
             * like Row Updating,Row Deleting,Page Index Changing,
             * RowEditing and so on....
             */
            SqlConnection con = new SqlConnection
                ("Server=.;Database=NewStudentDB;Trusted_Connection=true");
            SqlDataAdapter da = new SqlDataAdapter("select * from Users", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            grdData.DataSource = ds;
            grdData.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //what type of architecure did we use?
            //Now lets use disconnected for this we will use 
            //data grid control which is avialable under data controls.
            //it is difficult for us to check every time to go to databse
            //wether new record inserted or not so we will use
            //data grid control so that we can immediately check
            //any update ,insert or deleted on a table.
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
           // SqlConnection con = new SqlConnection("Server=.;Database=NewStudentDB;Trusted_Connection=true");
            SqlDataAdapter da = new SqlDataAdapter("select * from Users", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            grdData.DataSource = ds;
            grdData.DataBind();
            //lets create one more button called update and write the functionality
            //lets generate a click event and write those 8 steps
            //lets update one record out of 8.
            //lets update 6th record whose username is abc and password is xyz

        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con=new SqlConnection
                ("Server=.;Database=NewStudentDB;Trusted_Connection=true");
            con.Open();
            SqlCommand cmd = new SqlCommand
("update Users set password='" + txtpass.Text + "' where username='" + txtUsername.Text + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGrid();
            //after update we will delete a record for that we need to add a button
            //in the design and generate event for it and write the steps.
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con=new SqlConnection("Server=.;Database=NewStudentDB;Trusted_Connection=true");
            con.Open();
            SqlCommand cmd=new SqlCommand("delete users where username='"+txtUsername.Text+"'",con); 
            cmd.ExecuteNonQuery();
            con.Close();
            BindGrid();
            //as of now we have 8 records lets click on delete 
            //abc record we will delete 
        }

        protected void grdData_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {//
            //inorder to have page index we need to allow page index = true
            //and mention how many rows we want
            //under page index changine event we can place the size of rows
            //to display and what type of page setting we want we can mention.
            
           grdData.PageIndex= e.NewPageIndex ;
            BindGrid();
            /*
             * GridView Customization:
             * Whenever we want to display the data by using Gridview controel
             * according to our requirement like.
             * for example:
             * displaying radiobutton in one columns.
             * displaying checkbox in one columns then we have to customize the gridview control.
             * TO customize gridview control we can use properties ,methods,events
             * of gridview class.
             * 
             * Behaviour properties of GridView control:
             * Allow Paging: it is a boolean propety
             * true:Gridview  will supporting paging.
             * false(Default):GridView will not support paging.
             * 
             * AllowSorting:
             * true:GridView will support sorting:
             * false:Gridview will not support sorting.
             * sort direction: it will decide the sorting style wethere it is ascednging or 
             * descending.
             * 
             * AutoGenerate Delete button:
             * true:it will create a delete button with in one column of the gridview.
             * false:it will not create the delete button.
             * 
             * 
             * AutoGenerate Select button:
             * true:it will create a select button with in one column of the gridview.
             * false:it will not create the select button.
             * 
             * Autogenerate edit button:
             * true:it will create a edit button with in every row of the gridview.
             * false:it will not create the edit button.
             * 
             * Autogenerate columns:
             * true:it will display the columns automaticallyo or as it is.
             * false:To generate the columns we have to define some code according 
             * to the requirement.
             * 
             * 
             * Style properites of the grid view control:
             * Alternating row style:
             * it defines the style properties for every alternate row in gridview.
             * for example:
             * alternating row style=backcolor="red"
             * this will display every alternate row background color in red .
             * 
             * Row style:
             * it definews the style properies of the rows of the gridview.
             * for ex:
             * rowstyle-backcolor="green"
             * 
             * Edit row style:
             * it defiend the properties of editable row.
             * 
             * pagerstyle:
             * it defined the properties of pager style (when allowpagiing=true)
             * 
             * header style:
             * it defines the style properies of the header of the gridview.
             * 
             * footer style:
             * it defines the style properies of the footer of the gridview.
             * 
             * 
             * Apperance properites of the gridview:
             * cellpadding:
             * it represents the size of the cell.
             * 
             * cellspacing:
             * it represents the space between  the cell.
             * 
             * Gridlines:
             * 1)both (default)
             * 2_Horizontal:
             * 3)vertical:
             * 
             * 
             * State properties of the girdview(run time properties)
             * Columns:
             * This property is  representing the columns of the gridview,
             * every column of the gridview will be representing with one index
             * value .
             * 1st: column index value will be '0'.
             * 2nd:  column index value will be '1'. and so on..
             * using this property we can access any column of the gridview.
             * 
             * Rows:
             * This property is  representing the rows of the gridview,
             * every rows of the gridview will be representing with one index
             * value .
             * 1st: row index value will be '0'.
             * 2nd:  row index value will be '1'. and so on..
             * using this property we can access any row of the gridview.
             * 
             * 
             * Edit index:
             * using this property we can convert a row into editable mode as
             * well as we can convert from editable mode to normal mode.
             * Footerrow:IT is representing the footer row of the grid view
             * Headerrow:IT is representing the header row of the grid view
             * Pagecount(Allowpaging =true)
             * This property is representing the number of pages within the 
             * gridview.
             * PageIndex(Allowpaging= true)
             * when we are implementing paging gridview will display the 
             * data with in multiple pages.
             * 
             * 
             * Events of the Gridview:
             * 
             * RowDeleting,RowDeleted:
             * These both events will fire when the user click the delete button within the 
             * row of gridview.
             * RowDeleting will fire first then RowDeleted will fire next/
             * RowDeleting will fire after clicking the button ,before deleting the record.
             * RowDeleted will fire after clicking the button ,and after deleting the record.
             * 
             * RowEditing:This event will fire when user click edit button
             * with in the gridview rows.
             * 
             * RowUpdating,RowUpdated:
             * These both events will fire when the user click the update button within the 
             * row of gridview.
             * Rowupdating will fire first then Rowupdated will fire next/
             * Rowupdating will fire after clicking the button ,before updating the record.
             * RowUpdated will fire after clicking the button ,and after updating the record.
             * 
             * 
             * RowCommand:
             * This event will fire when user click any button within the gridview.
             * Instead of implementing mutiple events like row deleting,row editing and soon
             * we can achieve all these by using a single event called
             * Row Command.
             * 
             * RowCreated:
             * this event will fire when new row is created with in the gridview.
             * 
             * RowDataBound:
             * This event will fire when data is binding the gridview.
             * 
             * Page Index Changing ,Page index changed:
             * These both events will fire when user will click the page 
             * within the gridview.
             * Page index chaging will fire first then page index changed will fire next.
             * Page index chaging will fire after clicking the page link ,before changing 
             * the gridview page.
             * Page index changed will fire after clicking the page link ,and after clicking
             * the gridview page.
             * 
             * 
             * 
             * 
             */

        }
    }
}