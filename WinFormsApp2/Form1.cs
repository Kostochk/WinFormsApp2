using System.Diagnostics;
using System.Reflection;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private Process myProcess = new Process();
        public Form1()
        {
            InitializeComponent();

            LoadProcessList();
            DescribePerson();
        }

        private void DescribePerson()
        {
            try
            {


                // 1? task
                Assembly asm = Assembly.Load(AssemblyName.GetAssemblyName("PersonLibrary.dll"));
                Module? mod = asm.GetModule("PersonLibrary.dll");

                if (mod == null)
                {
                    processTable.Text = " Module PersonLibrary.dll not found!";
                    return;
                }

                processTable.Clear();




                // 2? task
                processTable.Text += "Class in DLL:\n";
                foreach (var type in mod.GetTypes())
                {
                    processTable.Text += $"{type.FullName}\n";
                }




                // 3? task
                Type? personType = mod.GetType("PersonLibrary.Person");
                if (personType == null)
                {
                    processTable.Text += "\n Class Person not found!\n";
                    return;
                }

                processTable.Text += $"\nFound class: {personType.FullName}\n";



                // 4? task
                object person = Activator.CreateInstance(personType, new object[] { "Kostia", "Kostrov", 30 });




                // 5? task
                string toStringResult = personType.GetMethod("ToString")?.Invoke(person, null)?.ToString() ?? "null";
                processTable.Text += $"\nToString(): {toStringResult}\n";




                // 6? task
                processTable.Text += "\n Method class Person:\n";
                foreach (var method in personType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    processTable.Text += $"- {method.Name}\n";
                }




                // 7? task
                processTable.Text += "\n class properties Person:\n";
                foreach (var prop in personType.GetProperties())
                {
                    processTable.Text += $"- {prop.Name}\n";
                }




                // 8? task

                PropertyInfo? firstNameProp = personType.GetProperty("FirstName");
                if (firstNameProp != null)
                {
                    string firstName = firstNameProp.GetValue(person)?.ToString() ?? "(null)";
                    processTable.Text += $"\nFirstName: {firstName}\n";
                }



                // 9? task
                PropertyInfo? ageProp = personType.GetProperty("Age");
                if (ageProp != null)
                {
                    ageProp.SetValue(person, 35);
                    string newToString = personType.GetMethod("ToString")?.Invoke(person, null)?.ToString() ?? "null";
                    processTable.Text += $"\n New age downloaded! ToString(): {newToString}\n";
                }



                // 10 task
                MethodInfo? printInfoMethod = personType.GetMethod("PrintInfo");
                if (printInfoMethod != null)
                {
                    processTable.Text += "\nMethod PrintInfo found! Call him - \n";
                    string? result = printInfoMethod.Invoke(person, null)?.ToString();
                    processTable.Text += $"Result PrintInfo(): {result}\n";
                }
                else
                {
                    processTable.Text += "\n Method PrintInfo not found!\n";
                }
            }
            catch (Exception ex)
            {
                processTable.Text = $"Error: {ex.Message}";
            }
        }

        private void LoadProcessList()
        {
            processTable.Clear();
            Process[] processes = Process.GetProcesses();

            processTable.Text += String.Format("{0, -28}{1, -10}\n", "Process name", "PID");
            foreach (var process in processes)
            {
                processTable.Text += String.Format("{0, -28}{1, -10}\n", process.ProcessName, process.Id);
            }
        }

        private void StartProcess_Click(object sender, EventArgs e)
        {
            myProcess.Start();
        }

        private void StopProcess_Click(object sender, EventArgs e)
        {
            myProcess.CloseMainWindow();
            myProcess.Close();
        }

        private void updateProcessList_Click(object sender, EventArgs e)
        {
            LoadProcessList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
