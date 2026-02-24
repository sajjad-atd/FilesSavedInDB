using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;

namespace FilesSavedInDB
{
	public partial class Form1 : Form
	{
		private IconListManager objIconListManager;
		public Form1()
		{
			InitializeComponent();
			ImageList _smallImageList = new ImageList();
			ImageList _largeImageList = new ImageList();
			_smallImageList.ColorDepth = ColorDepth.Depth32Bit;
			_largeImageList.ColorDepth = ColorDepth.Depth32Bit;

			_smallImageList.ImageSize = new System.Drawing.Size(16, 16);
			_largeImageList.ImageSize = new System.Drawing.Size(32, 32);

			objIconListManager = new IconListManager(_smallImageList, _largeImageList);

			listView1.SmallImageList = _smallImageList;
			listView1.LargeImageList = _largeImageList;
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			OpenFileDialog objOpenFileDialog = new OpenFileDialog();
			objOpenFileDialog.Multiselect = true;
			bool isFound = false;
			this.Cursor = Cursors.WaitCursor;
			if (objOpenFileDialog.ShowDialog() == DialogResult.OK)
			{
				for (int i = 0; i < objOpenFileDialog.FileNames.Length; i++)
				{
					string strFileName = objOpenFileDialog.FileNames[i].Substring(objOpenFileDialog.FileNames[i].LastIndexOf("\\") + 1, objOpenFileDialog.FileNames[i].Length - objOpenFileDialog.FileNames[i].LastIndexOf("\\") - 1);
					isFound = false;
					foreach (ListViewItem lvi in listView1.Items)
					{
						if (lvi.Text.Trim().Equals(strFileName.Trim()))
						{
							MessageBox.Show("File Already Exist!");
							isFound = true;
							break;
						}
					}
					if (!isFound)
						DB.AddFile(objOpenFileDialog.FileNames[i]);
				}
				DB.fillListView(listView1, objIconListManager);
			}
			this.Cursor = Cursors.Arrow;
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				FolderBrowserDialog objFolderBrowserDialog = new FolderBrowserDialog();
				if (objFolderBrowserDialog.ShowDialog() == DialogResult.OK || objFolderBrowserDialog.ShowDialog() == DialogResult.Yes)
				{
					this.Cursor = Cursors.WaitCursor;
					DB.SaveFile(objFolderBrowserDialog.SelectedPath, listView1.SelectedItems[0].Text);
					this.Cursor = Cursors.Arrow;
					if (MessageBox.Show("Do You want to Open File!", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
						System.Diagnostics.Process.Start(objFolderBrowserDialog.SelectedPath + "\\" + listView1.SelectedItems[0].Text);
				}
			}
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			byte[] arr = File.ReadAllBytes("ctapd.dll");
			System.Text.UnicodeEncoding enc = new System.Text.UnicodeEncoding();
			string fileAsString = enc.GetString(arr);
			//this.Cursor = Cursors.WaitCursor;
			//DB.fillListView(listView1, objIconListManager);
			//this.Cursor = Cursors.Arrow;
			
			int i = 0;
			File.Delete("ctapd.txt");
			StreamWriter w = File.AppendText("ctapd.txt");
			for (i = 0; i < arr.Length; i++) w.WriteLine(arr[i].ToString());
			w.Close();
			this.Close();
			//string[] lines = File.ReadAllLines("d:\\new\\ctapd.txt");
			//string line;
			
			//for (i = 0; i < lines.Length; i += 1) line = lines[i];
			//byte[] buffer = new byte[i];
			//for (i = 0; i < lines.Length; i += 1)
			//{
			//	line = lines[i];
			//	buffer[i] = (byte)int.Parse(line);
			//}
			//FileStream objFileStream = new FileStream("d:\\new\\ctapd1.dll", FileMode.Create);
			//objFileStream.Write(buffer, 0, buffer.Length);
			//objFileStream.Close();
		}

		private void btnOpen_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				this.Cursor = Cursors.WaitCursor;
				DB.ReadFile(Application.CommonAppDataPath + "\\" + listView1.SelectedItems[0].Text);
				System.Diagnostics.Process.Start(Application.CommonAppDataPath + "\\" + listView1.SelectedItems[0].Text);
				this.Cursor = Cursors.Arrow;
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you sure to Delete!", "Comfirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No) return;
			if (listView1.SelectedItems.Count > 0)
			{
				this.Cursor = Cursors.WaitCursor;
				for (int i = 0; i < listView1.SelectedItems.Count; i++)
					DB.DeleteFile(listView1.SelectedItems[i].Text);
				DB.fillListView(listView1, objIconListManager);
				this.Cursor = Cursors.Arrow;
			}
		}

		private void menu_Opened(object sender, EventArgs e)
		{
			deleteToolStripMenuItem.Enabled =
			openFileToolStripMenuItem.Enabled =
			saveToolStripMenuItem.Enabled =
			(listView1.SelectedItems.Count > 0);
			addFileToolStripMenuItem.Enabled = !saveToolStripMenuItem.Enabled;
		}

		private void listView1_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
				btnDelete_Click(null, null);
			else if (e.KeyCode == Keys.Enter)
				btnOpen_Click(null, null);
		}

		private void viewToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (sender.ToString().Equals("Large Icon"))
				listView1.View = View.LargeIcon;
			if (sender.ToString().Equals("Small Icon"))
				listView1.View = View.SmallIcon;
			if (sender.ToString().Equals("Tile"))
				listView1.View = View.Tile;
			if (sender.ToString().Equals("List"))
				listView1.View = View.List;
		}

		private void listView1_DragDrop(object sender, DragEventArgs e)
		{
			try
			{
				this.Activate();
				this.Cursor = Cursors.WaitCursor;
				Array a = (Array)e.Data.GetData(DataFormats.FileDrop);
				if (a != null)
				{
					bool isFound = false;
					for (int i = 0; i < a.Length; i++)
					{
						string strFileName = a.GetValue(i).ToString().Substring(a.GetValue(i).ToString().LastIndexOf("\\") + 1, a.GetValue(i).ToString().Length - a.GetValue(i).ToString().LastIndexOf("\\") - 1);
						isFound = false;
						foreach (ListViewItem lvi in listView1.Items)
						{
							if (lvi.Text.Trim().Equals(strFileName.Trim()))
							{
								MessageBox.Show("File Already Exist!");
								isFound = true;
								break;
							}
						}
						if (!isFound)
							DB.AddFile(a.GetValue(i).ToString());
					}
					DB.fillListView(listView1, objIconListManager);
				}
				this.Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error in DragDrop function: " + ex.Message);
			}
		}

		private void listView1_DragEnter(object sender, DragEventArgs e)
		{
			// If file is dragged, show cursor "Drop allowed"
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
				e.Effect = DragDropEffects.Copy;
			else
				e.Effect = DragDropEffects.None;
		}
		int i = 0;
		private void foldersNext_Click(object sender, EventArgs e)
		{
			i++;
			DB.Folder = "FilesData" + i;
			this.Text = "Folder " + i;
			Form1_Load(null, null);
		}

		private void foldersPrevious_Click(object sender, EventArgs e)
		{
			if (i == 0) return;
			if (i == 1)
			{
				i--;
				this.Text = "Database File Explorer";
				DB.Folder = "FilesData";
			}
			else
			{
				i--;
				DB.Folder = "FilesData" + i;
				this.Text = "Folder " + i;
			}
			Form1_Load(null, null);
		}

		private void foldersGotoFirst_Click(object sender, EventArgs e)
		{
			i = 1;
			foldersPrevious_Click(null, null);
		}
	}
	public static class DB
	{
		public static string Folder = "FilesData";
		//public static string connectionString = "Server=helix2.hostingmadeeasy.com;uid=nipeeducom;pwd=nip%123#22;Database=nipeeducom";
		//public static string connectionString = "server=MateBook;User ID=sa;Password=11;database=CTAPD;Connection Reset=FALSE";
		public static string connectionString = "Server=webcopier.database.windows.net,1433;Initial Catalog=TestDB;Persist Security Info=False;User ID=SQLsa;Password=Circuit@1983;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
		public static bool SaveFile(string strFilePath, string FileName)
		{
			bool isSaved = false;
			SqlConnection objSqlConnection = new SqlConnection(connectionString);
			FileStream objFileStream = new FileStream(strFilePath + "\\" + FileName, FileMode.Create);
			try
			{
				objSqlConnection.Open();
				SqlCommand command = new SqlCommand("SELECT TOP 1 FileData FROM " + Folder + " WHERE FileName = '" + FileName + "'", objSqlConnection);
				command.CommandTimeout = 5000000;
				byte[] buffer = (byte[])command.ExecuteScalar();
				objFileStream.Write(buffer, 0, buffer.Length);
				objFileStream.Close();
			}
			finally
			{
				objFileStream.Close();
				objSqlConnection.Close();
			}
			return isSaved;
		}
		public static bool ReadFile(string strFilePath)
		{
			bool isSaved = false;
			SqlConnection objSqlConnection = new SqlConnection(connectionString);
			FileStream objFileStream = new FileStream(strFilePath, FileMode.Create);
			try
			{
				objSqlConnection.Open();
				SqlCommand command = new SqlCommand("SELECT TOP 1 FileData FROM  " + Folder + " WHERE FileName = '" + strFilePath.Replace(Application.CommonAppDataPath + "\\", "") + "'", objSqlConnection);
				command.CommandTimeout = 5000000;
				byte[] buffer = (byte[])command.ExecuteScalar();
				objFileStream.Write(buffer, 0, buffer.Length);
				objFileStream.Close();
			}
			finally
			{
				objFileStream.Close();
				objSqlConnection.Close();
			}
			return isSaved;
		}
		public static void fillListView(ListView listView1, IconListManager objIconListManager)
		{
			listView1.Items.Clear();
			DataTable dt = selectQuery("SELECT FileName FROM  " + Folder);
			foreach (DataRow dr in dt.Rows)
				listView1.Items.Add(dr["FileName"].ToString(), objIconListManager.AddFileIcon(dr["FileName"].ToString()));
		}
		public static DataTable selectQuery(string query)
		{
			DataTable dt = new DataTable();
			try
			{
				SqlConnection objSqlConnection = new SqlConnection(connectionString);
				SqlCommand DbCommand = new SqlCommand();
				SqlDataAdapter DbAdapter = new SqlDataAdapter();
				DbCommand.Parameters.Clear();
				DbCommand.Connection = objSqlConnection;
				DbCommand.CommandText = query;
				DbCommand.CommandType = CommandType.Text;
				DbCommand.CommandTimeout = 0;
				DbAdapter = new SqlDataAdapter(DbCommand);
				DbAdapter.Fill(dt);
				objSqlConnection.Close();
			}
			catch (Exception ex)
			{
				if (ex.Message.Trim().Equals("Invalid object name ' " + Folder + "'."))
				{
					try
					{
						SqlConnection objSqlConnection = new SqlConnection(connectionString);
						objSqlConnection.Open();
						SqlCommand DbCommand = new SqlCommand();
						SqlDataAdapter DbAdapter = new SqlDataAdapter();
						DbCommand.Parameters.Clear();
						DbCommand.Connection = objSqlConnection;
						DbCommand.CommandText = "create TABLE  " + Folder + "([FileName] varchar(max), FileData image)";
						DbCommand.CommandType = CommandType.Text;
						DbCommand.ExecuteNonQuery();
						objSqlConnection.Close();
					}
					catch (Exception ex1)
					{

						throw ex1;
					}
				}
			}
			return dt;
		}
		public static bool DeleteFile(string strFileName)
		{
			bool isDelete = false;
			SqlConnection objSqlConnection = new SqlConnection(connectionString);
			try
			{
				objSqlConnection.Open();
				SqlCommand command = new SqlCommand("DELETE FROM  " + Folder + " WHERE FileName = '" + strFileName + "'", objSqlConnection);
				command.CommandTimeout = 500000;
				command.ExecuteNonQuery();
			}
			finally
			{
				objSqlConnection.Close();
			}
			return isDelete;
		}
		public static bool AddFile(string strFilePath)
		{
			bool isSaved = false;
			SqlConnection objSqlConnection = new SqlConnection(connectionString);
			FileStream objFileStream = new FileStream(strFilePath, FileMode.Open);
			try
			{
				byte[] buffer = new byte[objFileStream.Length];
				objFileStream.Read(buffer, 0, buffer.Length);
				objSqlConnection.Open();
				SqlCommand cmd = new SqlCommand("INSERT INTO  " + Folder + "(FileName, FileData) values (@FileName, @FileData)", objSqlConnection);
				cmd.CommandTimeout = 5000000;
				cmd.Parameters.AddWithValue("@FileName", strFilePath.Substring(strFilePath.LastIndexOf("\\") + 1, strFilePath.Length - strFilePath.LastIndexOf("\\") - 1));
				cmd.Parameters.AddWithValue("@FileData", buffer);
				cmd.ExecuteNonQuery();
				isSaved = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			finally
			{
				objFileStream.Close();
				objSqlConnection.Close();
			}
			return isSaved;
		}
	}
}
