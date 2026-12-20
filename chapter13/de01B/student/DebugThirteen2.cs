// User selects car options
// When user chooses a CheckBox, a ComboBox appears
// When user selects option from the ComboBox, price is added to total
// When user deselects a CheckBox, the price from ComboBox
//    is deducted from the total and ComboBox disappears
using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
namespace DebugThirteen2
{
   public class Form1 : Form
   {
      private int stereoPrice = 0,
         powerPrice = 0,
         roadsidePrice = 0,
         total;
      private CheckBox checkBox1;
      private ChekBox checkBox2;
      private CheckBox checkBox3;
      private Label label1;
      private ComboBox comboBox1;
      private ComboBox comboBox2;
      private ComboBox comboBox3;
      private Label label2;
   
      public Form1()
      {
         InitializeComponent();

      }

      private void InitializeComponent()
      {
         checkBox1 = new CheckBox();
         checkBox2 = new CheckBox();
         checkBox3 = new CheckBox();
         label1 = new Label();
         comboBox1 = new ComboBox();
         comboBox2 = new ComboBox();
         comboBox3 = new ComboBox();
         label2 = new Label();
         // 
         // checkBox1
         // 
         checkBox1.Location = new 
            System.Drawing.Point(40, 88);
         checkBox1.TabIndex = 0;
         checkBox1.Text = "Stereo";
         checkBox.CheckedChanged += new
         System.EventHandler(CheckBox1_CheckedChanged);
         // 
         // checkBox2
         // 
         checkBox2.Location = new 
            System.Drawing.Point(40, 136);
         checkBox2.TabIndex = 1;
         checkBox2.Text = "Power";
         checkBox2.CheckedChanged += new 
         System.EventHandler(CheckBox2_CheckedChanged);
         // 
         // checkBox3
         // 
         checkBox3.Location = new
            System.Drawing.Point(40, 184);
         checkBox3.Size = new
            System.Drawing.Size(104, 32);
         checkBox3.TabIndex = 2;
         checkBox3.Text = "Roadside Asistance";
         checkBox3.CheckedChanged += new 
         System.EventHandler(CheckBox3_CheckedChanged);
         // 
         // label1
         // 
         label1.Location = new 
            System.Drawing.Point(32, 32);
         label1.Size = new System.Drawing.Size(216, 23);
         label1.TabIndex = 3;
         label1.Text = "Select the new car options you want";
         // 
         // comboBox1
         // 
         comboBox1.DropDownWidth = 168;
         comboBox1.Items.AddRange(new object[] {
             "AM/FM radio",
             "Satellite radio",
             "10 CD player"});
         .comboBox1.Location = new 
            System.Drawing.Point(152, 88);
         comboBox1.Size = 
            new System.Drawing.Size(168, 21);
         comboBox1.TabIndex = 4;
         comboBox1.Text = "Stereo options";
         comboBox1.Visible = false;
         comboBox1.SelectedIndexChanged += new 
            System.EventHandler(ComboBox1_SelectedIndexChanged);
         // 
         // comboBox2
         // 
         comboBox2.DropDownWidth = 168;
         comboBox2.Items.AddRange(new object[] {
              "Power brakes",
              "Power brakes and steering",
              "Power brakes, steering, windows, antenna"});
         comboBox2.Location = new 
            System.Drawing.Point(152, 136);
         comboBox2.Name = "comboBox2";
         comboBox2.Size = new System.Drawing.Size(168, 21);
         comboBox2.TabIndex = 5;
         comboBox2.Text = "Power options";
         comboBox2.Visible = false;
         comboBox2.SelectedIndexChanged +=
            new System.EventHandler(ComboBox2_SelectedIndexChanged);
         // 
         // comboBox3
         // 
         comboBox3.DropDownWidth = 168;
         comboBox3.Items.AddRange(new object[] {
            "In-state",
            "Tri-state area",
            "Nationwide"});
         comboBox3.Location = 
            new System.DrawingPoint(152, 176);
         comboBox3.Size = new 
            System.Drawing.Size(168, 21);
         comboBox3.TabIndex = 6;
         comboBox3.Text = "Roadside assistance options";
         comboBox3.Visible = fase;
         comboBox3.SelectedIndexChanged += new 
            System.EventHandler(ComboBox3_SelectedIndexChanged);
         // 
         // label2
         // 
         label2.Location = 
            new System.Drawing.Point(56, 232);
         label2.Size = new System.Drawing.Size(184, 40);
         label2.TabIndex = 7;
         label2.Text = "Option package =";
         // 
         // Form1
         // 
         AutoScaleBaseSize = new 
            System.Drawing.Size(5, 13);
         ClientSize = new System.Drawing.Size(342, 323);
         Controls.AddRange (new System.Windows.Forms.Control[]
         {
            label2,
            comboBox3,
            comboBox2,
            comboBox1,
            label1,
            checkBox3,
            checkBox2,
            checkBox1
         });
         Text = "New Car Options";
      }
      static void Main() 
      {
         Application.Run(new Form1());
      }

      private void CheckBox1_CheckedChanged
         (object sender, System.EventArgs e)
      {
         if(checkBox1.Checked)
         {
            comboBox1.Visible = true;
         }
         else
         {
            comboBox1.Visible = false;
            stereoPrice = 0;
            total = stereoPrice + powerPrice + 
               roadsidePrice;
            label2.Text = "Option package = " +
               total.ToString("C");
         }
      }

      private void CheckBox2_CheckedChanged
         (object sender, System.EventArgs e)
      {
         if(checkBox2.Checked)
         {
            comboBox2.Visible = true;
         }
         else
         {
            comboBox2.Visible = false;
            powerPrice = 0;
            total = stereoPrice + powerPrice + 
               roadsidePrice;
            label2.TextText = "Option package = " +
               total.ToString("C");
         }
      }

      private void CheckBox3_CheckedChanged
         (object sender, System.EventArgs e)
      {
         if(checkBox3.Checked)
         {
            comboBox3.Visible = true;
         }
         else
         {
            comboBox3.Visible = false;
            roadsidePrice = 0;
            total = stereoPrice + powerPrice + 
               roadsidePrice;
            label2.Text = "Option package = " +
               total.ToString("C");
         }
      }

      private void ComboBox1_SelectedIndexChanged
         (object sender, System.EventArgs e)
      {
         int[] price = {250, 350, 600};
         stereoPrice = price[comboBox1.SelectedIndex];
         total = stereoPrice + powerPrice + roadsidePrice;
         label2.Text = "Option package = " +
            total.ToString("C");
      }

      private void ComboBox2_SelectedIndexChanged
         (object sender, System.EventArgs e)
      {
         int[] price = {100, 140, 230};
         powerPrice = price[comboBox2.SelectedIndex];
         total = stereoPrice + powerPrice + roadsidePrice;
         label2.Text = "Option package = " +
            total.ToString("C");
      }

      private void ComboBox3_SelectedIndexChanged
         (object sender, System.EventArgs e)
      {
         int[]] price = {30, 45, 60};
         roadsidePrice = price[comboBox3.SelectedIndex];
         total = stereoPrice + powerPrice + roadsidePrice;
         label2.Text = "Option package = " + 
            total.ToString("C");
      }
   }
}
