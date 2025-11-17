using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WndArrange
{
    public partial class Form1 : Form
    {
        public const int STANDARD_WND_W = 667;
        public const int STANDARD_WND_H = 405;
        public const int TASKMENU_H = 50;

        public const int DIR_TP_LF = 1; //从上到下，从左到右
        public const int DIR_LF_TP = 2; //从左到右，从上到下

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Main(DIR_TP_LF);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Main(DIR_LF_TP);
        }

        private void Main(int dir)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("请输入窗口名", "提示");
                return;
            }

            SaveToFile();

            //调用
            ListTitleHandle = new List<IntPtr>();
            EnumWindows(PrintWindow, textBox1.Text);
            ListTitleHandle.Sort((d1, d2) => { return GetProcessStartTimeByHwnd(d1).Ticks.CompareTo(GetProcessStartTimeByHwnd(d2).Ticks); });

            if(ListTitleHandle.Count == 0)
            {
                MessageBox.Show("未找对应的窗口", "提示");
                return;
            }

            List<IntPtr> winds = ListTitleHandle;
            int n = 0, xCount = 0, yCount = 0, i = 0, h = 0, HwndExs = 0;
            int screenW = Screen.PrimaryScreen.Bounds.Width;
            int screenH = Screen.PrimaryScreen.Bounds.Height - TASKMENU_H;
            int winW = 0;
            int winH = 0;

            n = ListTitleHandle.Count;
            float wndRatio = STANDARD_WND_W*1f / STANDARD_WND_H*1f;

            if (n <= 4)
            {
                //2 * 4
                xCount = 2;
                yCount = 2;
                winH = screenH / 2; //用高度计算宽度，不然会超出屏幕
                winW = (int)(winH * wndRatio);
            }
            else if (n <= 6)
            {
                xCount = 3;
                yCount = 2;
                winW = screenW / xCount;
                winH = (int)(winW / wndRatio);
            }
            else
            {
                //n x 4
                yCount = (int)(n / 4);
                if(n % 4 > 0)
                {
                    yCount = yCount + 1;
                }
                winW = screenW / xCount;
                winH = (int)(winW / wndRatio);
            }

            Console.WriteLine(winW + " " + winH);

            var xIndex = 0;
            var yIndex = 0;
            for (i = 0; i < winds.Count; i++)
            {
                //UBound(MyArray)
                //h = Clng(MyArray(i))
                //Call Plugin.Window.Size(h, winW, winH)
                //Call Plugin.Window.Move(h, xIndex * winW, yIndex * winH)
                MoveWindow(winds[i], xIndex * winW, yIndex * winH, winW, winH, false);

                if (dir == DIR_LF_TP)
                {
                    xIndex = xIndex + 1;
                    if(xIndex == xCount)
                    {
                        xIndex = 0;
                        yIndex = yIndex + 1;
                    }
                }
                else if(dir == DIR_TP_LF)
                {
                    yIndex = yIndex + 1;
                    if (yIndex == yCount)
                    {
                        yIndex = 0;
                        xIndex = xIndex + 1;
                    }
                }
            }
        }
        
        //函数指针类型
        delegate bool deleWindowsProc(IntPtr hWnd, string lParam);

        [DllImport("user32.dll")]
        static extern int EnumWindows(deleWindowsProc hWnd, string lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern int GetWindowText(IntPtr hWnd, StringBuilder lpText, int nCount);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int MoveWindow(IntPtr hWnd, int x, int y, int nWidth, int nHeight, bool BRePaint);

        [DllImport("Oleacc.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetProcessHandleFromHwnd(IntPtr hwnd);

        [DllImport("Kernel32.dll", CharSet = CharSet.Auto)]
        public static extern long GetProcessId(IntPtr hwnd);

        //存储句柄集合
        List<IntPtr> ListTitleHandle;
        //回调函数
        bool PrintWindow(IntPtr hWnd, string lParam)
        {
            //分配空间
            var sb = new StringBuilder(50);
            GetWindowText(hWnd, sb, sb.Capacity);
            //注意某些窗口没有标题
            if (sb.ToString() != String.Empty && sb.ToString().Contains(lParam))
            {
                Console.WriteLine(sb.ToString());
                ListTitleHandle.Add(hWnd);
            }
            //返回True继续往下回调，返回False终止
            return true;
        }

        private DateTime GetProcessStartTimeByHwnd(IntPtr hwnd)
        {
            //IntPtr handle = GetProcessHandleFromHwnd(hwnd);
            var ps = Process.GetProcesses();
            foreach (var process in ps)
            {
                if (process.MainWindowHandle == hwnd)
                {
                    return process.StartTime;
                }
            }
            return DateTime.MinValue;
            //int processId = (int)GetProcessId(handle);
            //return GetProcessStartTimeById(processId);
        }

        private DateTime GetProcessStartTimeById(int processId)
        {
           var p = Process.GetProcessById(processId);
            if (p != null)
            {
                Console.WriteLine(p.ProcessName);
                return p.StartTime;
            }

            return DateTime.MinValue;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "userinput.txt");
            // 若文件存在，则读取内容并显示
            if(File.Exists(filePath))
            {
                textBox1.Text = File.ReadAllText(filePath);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void SaveToFile()
        {
            // 定义文件路径（保存在程序运行目录下）
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "userinput.txt");
            // 将 TextBox 内容写入文件
            File.WriteAllText(filePath, textBox1.Text);
        }
    }

}
