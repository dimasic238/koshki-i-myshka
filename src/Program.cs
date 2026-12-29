using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("Cats and Rat")]
[assembly: AssemblyDescription("Кошки и мышка — игра против компьютера")]
[assembly: AssemblyProduct("Cats and Rat")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]

namespace CatsAndRat
{
    sealed class GameWindow : Form
    {
        readonly Scene scene=new Scene();
        readonly Interaction state=new Interaction();
        readonly Stopwatch clock=Stopwatch.StartNew();
        readonly Timer animation=new Timer { Interval=15 };
        public GameWindow()
        {
            Text="Cats and Rat — Кошки и мышка";
            Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            BackColor=Color.FromArgb(16,30,64);
            AutoScaleMode=AutoScaleMode.None;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Opaque,true);
            Rectangle work=Screen.FromPoint(Cursor.Position).WorkingArea;
            float scale;
            using(Graphics g=CreateGraphics()) scale=g.DpiX/96f;
            scale=Math.Min(scale,Math.Min((work.Width-48f)/Scene.W,(work.Height-78f)/Scene.H));
            ClientSize=new Size((int)(Scene.W*scale),(int)(Scene.H*scale));
            MinimumSize=new Size(Math.Min(720,Width),Math.Min(505,Height));
            StartPosition=FormStartPosition.Manual;
            Location=new Point(work.X+(work.Width-Width)/2,work.Y+(work.Height-Height)/2);
            animation.Tick+=delegate
            {
                if(state.Tick(clock.ElapsedMilliseconds)) RefreshUI();
                else UpdateTimer();
            };
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animation.Dispose(); scene.Dispose();
                if(Icon!=null) Icon.Dispose();
            }
            base.Dispose(disposing);
        }
        void UpdateTimer()
        {
            animation.Enabled=state.Page==Page.Board &&
                (state.Flying || state.Game.Computer || state.Notice!=null || state.Now-state.FinishTime<1850);
        }
        void RefreshUI()
        {
            Cursor=state.Pointing ? Cursors.Hand:Cursors.Default;
            UpdateTimer();
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            scene.Draw(e.Graphics,ClientSize,state);
        }
        PointF TranslatePoint(Point client)
        {
            float k=Scene.Scale(ClientSize);
            if(k<=0) return new PointF(-1,-1);
            return new PointF((client.X-ClientSize.Width/2f)/k+Scene.W/2f,
                              (client.Y-ClientSize.Height/2f)/k+Scene.H/2f);
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (state.MovePointer(TranslatePoint(e.Location))) RefreshUI();
            base.OnMouseMove(e);
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            state.Tick(clock.ElapsedMilliseconds);
            if(e.Button==MouseButtons.Left) state.Down(TranslatePoint(e.Location));
            else if(e.Button==MouseButtons.Right) state.Cancel();
            RefreshUI();
            base.OnMouseDown(e);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            state.Tick(clock.ElapsedMilliseconds);
            if(e.Button==MouseButtons.Left) state.Up(TranslatePoint(e.Location));
            RefreshUI();
            base.OnMouseUp(e);
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            if (!Capture) {state.LostCapture(); RefreshUI();}
            base.OnMouseLeave(e);
        }
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            if (!Capture) {state.LostCapture(); RefreshUI();}
            base.OnMouseCaptureChanged(e);
        }
        protected override bool ProcessCmdKey(ref Message msg,Keys keyData)
        {
            Keys key=keyData & Keys.KeyCode;
            if(key==Keys.Escape || key==Keys.Tab || key==Keys.F1 || key==Keys.F2 ||
                key==Keys.Enter || key==Keys.Space || (key>=Keys.Left && key<=Keys.Down) ||
                keyData==(Keys.Control|Keys.Z))
            {
                state.Tick(clock.ElapsedMilliseconds);
                state.Key(key,(keyData&Keys.Control)!=0,(keyData&Keys.Shift)!=0);
                RefreshUI();
                return true;
            }
            return base.ProcessCmdKey(ref msg,keyData);
        }
    }

    static class Program
    {
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GameWindow());
        }
    }
}
