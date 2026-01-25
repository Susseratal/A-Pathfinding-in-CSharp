
namespace aStar
{
    partial class AStarPathfinding
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // AStarPathfinding
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 1153);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AStarPathfinding";
            Text = "A* Pathfinding";
            Activated += AStarPathfinding_Activated;
            Load += AStarPathfinding_Load;
            Click += AStarPathfinding_Click;
            Paint += AStarPathfinding_Paint;
            KeyPress += AStarPathfinding_KeyPress;
            Resize += AStarPathfinding_Resize;
            ResumeLayout(false);
        }

        #endregion
    }
}
