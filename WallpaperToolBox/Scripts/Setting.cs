using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization;
using System.Windows.Forms;
using Sunny.UI;
using System.Threading;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;

namespace WallpaperToolBox
{
    [DataContract, Serializable]
    internal class Setting
    {
        /// <summary>
        /// 壁纸存放目录
        /// </summary>
        [DataMember]
        public string storePath { get; set; }
        /// <summary>
        /// 本地壁纸备份目录
        /// </summary>
        [DataMember]
        public string localBackupPath { get; set; }
        /// <summary>
        /// 官方壁纸备份目录
        /// </summary>
        [DataMember]
        public string backupPath { get; set; }
        /// <summary>
        /// 壁纸导出目录
        /// </summary>
        [DataMember]
        public string unpackPath { get; set; }
        /// <summary>
        /// 用户电脑名称
        /// </summary>
        [DataMember]
        public string userPCName { get; set; }
    }

    /// <summary>
    /// 设置管理类
    /// </summary>
    internal class SettingManager
    {
        #region 常量
        public static string Version { get;  private set; }

        public const string TitleText = "Wallpaper工具箱 - v";
        public const string UnpackDirectorySuffix = "_unpack";
        public const string WallpaperEngineProcessName = "wallpaper32";

        public const int PreviewRowsHeight = 100;
        public const int PreviewImageSize = 96;
        public const int PreviewInformationPictureSize = 150;

        #region 常量_提示

        public const string PreviewDeleteEmptyTip = "请勾选需要删除的壁纸";
        public const string PreviewUnpackSelectEmptyTip = "请勾选需要解包的壁纸";
        public const string PreviewUnpackPathEmptyTip = "请设置壁纸解包后的存放目录！";
        public const string PreviewToBackupSelectEmptyTip = "请勾选需要添加到官方备份目录的壁纸";
        public const string PreviewToBackupPathEmptyTip = "请设置官方备份的目录！";
        public const string PreviewLocalBackupPathEmptyTip = "请设置本地备份目录！";
        public const string PreviewContentratingEmptyTip = "无年龄分级";
        public const string PreviewTypeEmptyTip = "无壁纸类型";
        public const string PreviewContentTip = "左键查看\n左键双击打开目录\n右键勾选\nshift+右键范围勾选\nctrl+右键范围取消";
        public const string PreviewContentTip_2 = "左键单击选择\n双击打开目录\n单击列表第一列可勾选/取消勾选";

        #region 常量_提示_设置页面
        public const string SettingStoreSelectDirViewTip = "请选择创意工坊壁纸的存放目录";
        public const string SettingStoreEmptyPathTip = "使用右侧按钮打开创意工坊壁纸的存放目录，或直接将目录拖入此处。";
        public const string SettingStoreWaitLoadTip = "请等待创意工坊壁纸文件读取完成";

        public const string SettingBackupSelectDirViewTip = "请选择Wallpaper Engine的备份目录";
        public const string SettingBackupEmptyPathTip = "使用右侧按钮打开Wallpaper Engine的备份目录，或直接将目录拖入此处。";
        public const string SettingBackupWaitLoadTip = "请等待Wallpaper Engine的备份文件读取完成";

        public const string SettingLocalBackupSelectDirViewTip = "请选择本地的壁纸备份目录";
        public const string SettingLocalBackupEmptyPathTip = "使用右侧按钮打开本地的壁纸备份目录，或直接将目录拖入此处。";
        public const string SettingLocalBackupWaitLoadTip = "请等待本地备份的壁纸文件读取完成";

        public const string SettingUnpackSelectDirViewTip = "请选择壁纸解包后的存放目录";
        public const string SettingUnpackEmptyPathTip = "使用右侧按钮打开壁纸解包后的存放目录，或直接将目录拖入此处。";
        public const string SettingUnpackWaitLoadTip = "请等待解包后的壁纸文件读取完成";
        #endregion 常量_提示_设置页面

        #region 常量_提示_本地备份管理页面_差异变更管理页面
        public const string DataGridViewEmptyTip = "未发现有变更的壁纸\n可以按下重新读取并刷新列表\n或检查下过滤选项\n和设置的路径";
        public const string SyncSelectEmptyTip = "未勾选需要同步的壁纸";
        public const string RollbackSelectEmptyTip = "未勾选需要撤销更改的壁纸";
        #endregion 常量_提示_本地备份管理页面_差异变更管理页面

        #region 常量_提示_解包页面
        public const string StoreViewEmptyTip = "一张壁纸都没找到\n可以按下刷新试试\n或检查下过滤选项\n和设置的路径";
        public const string StoreViewSelectEmptyTip = "请勾选需要解包的壁纸";

        public const string UnpackViewEmptyTip = "一张已解包壁纸都没找到\n可以按下刷新试试\n或检查下过滤选项\n和设置的路径";

        #endregion 常量_提示_解包页面

        #endregion 常量_提示

        #endregion 常量

        /// <summary>
        /// 程序设置
        /// </summary>
        public static Setting setting = new Setting();
        /// <summary>
        /// 当前程序所在目录路径
        /// </summary>
        public static string currentDirectoryPath = "";

        private static string m_SettingFilePath = "";
        private static string m_UserPCName;

        #region 接口
        public SettingManager()
        {
        }

        public static void Init()
        {
            currentDirectoryPath = AppDomain.CurrentDomain.BaseDirectory;
            m_SettingFilePath = currentDirectoryPath + "Setting.json";
            m_UserPCName = SystemInformation.ComputerName;

            // 获取版本号
            Version = Assembly.GetExecutingAssembly().GetName().Version.ToString();

            if (!File.Exists(m_SettingFilePath))
            {
                InitSetting();
            }
            else
            {
                LoadSetting();

                // 更换环境或用户，重置设置
                if (setting.userPCName != m_UserPCName)
                {
                    InitSetting();
                }
            }
        }

        public static void SaveSetting()
        {
            string json = Tools.SettingToJson(setting);
            Tools.WriteFile(m_SettingFilePath, json);

            AfterSaveSetting();
        }

        public static void LoadSetting()
        {
            string json = Tools.ReadFile(m_SettingFilePath, false);
            setting = Tools.JsonToSetting(json);
        }

        #endregion 接口

        private static void InitSetting()
        {
            setting = new Setting();
            setting.userPCName = SystemInformation.ComputerName;
            SaveSetting();
        }

        private static void AfterSaveSetting()
        {
            WallpaperManager.Init();
        }
    }

    /// <summary>
    /// 壁纸预览列表 临时放在这里
    /// <para>同时控制新增、修改、删除的变更管理列表
    /// </para>
    /// </summary>
    public class WallpaperDataGridView : WallpaperFlowPanelBase
    {
        UIDataGridView m_NewGridView;
        UIDataGridViewFooter m_NewGridViewFooter;
        InformationGroupBox m_newInformationGroupBox;
        List<Wallpaper> m_NewWallpaperList = new List<Wallpaper>();
        List<int> m_NewSelectedIndexList = new List<int>();

        UIDataGridView m_ChangedGridView;
        UIDataGridViewFooter m_ChangedGridViewFooter;
        InformationGroupBox m_changedInformationGroupBox;
        List<Wallpaper> m_ChangedWallpaperList = new List<Wallpaper>();
        List<int> m_ChangedSelectedIndexList = new List<int>();

        UIDataGridView m_DelGridView;
        UIDataGridViewFooter m_DelGridViewFooter;
        InformationGroupBox m_delInformationGroupBox;
        List<Wallpaper> m_DelWallpaperList = new List<Wallpaper>();
        List <int> m_DelSelectedIndexList = new List<int>();

        WallpaperFlowLayoutPanel m_StorePanel;
        WallpaperFlowLayoutPanel m_LocalBackupPanel;
        WallpaperFlowLayoutPanel m_BackupPanel;

        /// <summary>
        /// 壁纸同步进度管理后台
        /// </summary>
        BackgroundWorker m_SyncProgressWorker = new BackgroundWorker();
        /// <summary>
        /// 壁纸撤销更改进度管理后台
        /// </summary>
        BackgroundWorker m_RollbackProgressWorker = new BackgroundWorker();

        #region 接口
        public override void Init(
            UIForm uIForm,
            UIProcessBar processBar,
            WallpaperLoader wallpaperLoader,
            UISwitch everySwitch,
            UISwitch questionableSwitch,
            UISwitch matureSwitch)
        {
            base.Init(uIForm, processBar, wallpaperLoader, everySwitch, questionableSwitch, matureSwitch);
            isInited = false;
        }

        /// <summary>
        /// 初始化托管的滑动列表
        /// </summary>
        public void InitAllDataGridViews(UIDataGridView newGridView,
            UIDataGridViewFooter newFooter,
            InformationGroupBox newInformationGroupBox,
            UIDataGridView changedGridView,
            UIDataGridViewFooter changedFooter,
            InformationGroupBox changedInformationGroupBox,
            UIDataGridView delGridView,
            UIDataGridViewFooter delFooter,
            InformationGroupBox delInformationGroupBox,
            WallpaperFlowLayoutPanel storePanel,
            WallpaperFlowLayoutPanel localBackupPanel,
            WallpaperFlowLayoutPanel backupPanel)
        {
            DataGridViewCellEventHandler onClick = new DataGridViewCellEventHandler(DataGridViewCellClick);
            DataGridViewCellEventHandler onDoubleClick = new DataGridViewCellEventHandler(DataGridViewCellDoubleClick);

            m_NewGridView = newGridView;
            m_NewGridViewFooter = newFooter;
            m_newInformationGroupBox = newInformationGroupBox;
            m_NewGridView.CellClick += onClick;
            m_NewGridView.CellDoubleClick += onDoubleClick;


            m_ChangedGridView = changedGridView;
            m_ChangedGridViewFooter = changedFooter;
            m_changedInformationGroupBox = changedInformationGroupBox;
            m_ChangedGridView.CellClick += onClick;
            m_ChangedGridView.CellDoubleClick += onDoubleClick;

            m_DelGridView = delGridView;
            m_DelGridViewFooter = delFooter;
            m_delInformationGroupBox = delInformationGroupBox;
            m_DelGridView.CellClick += onClick;
            m_DelGridView.CellDoubleClick += onDoubleClick;

            m_StorePanel = storePanel;
            m_LocalBackupPanel = localBackupPanel;
            m_BackupPanel = backupPanel;

            InitInformationGroupBoxs();

            InitDataGridView(m_NewGridView, m_NewGridViewFooter);
            InitDataGridView(m_ChangedGridView, m_ChangedGridViewFooter);
            InitDataGridView(m_DelGridView, m_DelGridViewFooter);

            m_ProgressBar.Hide();
            panelUpdateState = VieweUpdateState.Updated;

            isInited = true;
        }

        /// <summary>
        /// 初始化所有壁纸信息UI
        /// </summary>
        public void InitInformationGroupBoxs()
        {
            m_newInformationGroupBox.Init();
            m_changedInformationGroupBox.Init();
            m_delInformationGroupBox.Init();
        }

        /// <summary>
        /// 设置全选按钮(变更页面专用)
        /// </summary>
        public void SetSelectAllBtns(UIButton newBtn, UIButton changedBtn, UIButton delBtn)
        {
            newBtn.Click += (sender, e) =>
            {
                if (panelUpdateState != VieweUpdateState.Updated)
                {
                    return;
                }

                SelectAll(m_NewSelectedIndexList, m_NewWallpaperList);
                UpdateCheckBoxCell(m_NewGridView, m_NewSelectedIndexList);
            };

            changedBtn.Click += (sender, e) =>
            {
                if (panelUpdateState != VieweUpdateState.Updated)
                {
                    return;
                }

                SelectAll(m_ChangedSelectedIndexList, m_ChangedWallpaperList);
                UpdateCheckBoxCell(m_ChangedGridView, m_ChangedSelectedIndexList);
            };

            delBtn.Click += (sender, e) =>
            {
                if (panelUpdateState != VieweUpdateState.Updated)
                {
                    return;
                }

                SelectAll(m_DelSelectedIndexList, m_DelWallpaperList);
                UpdateCheckBoxCell(m_DelGridView, m_DelSelectedIndexList);
            };
        }

        /// <summary>
        /// 设置UI按钮
        /// </summary>
        public void SetUIBtn(UIButton syncBtn, UIButton rollbackBtn)
        {
            // 同步按钮
            syncBtn.Click += (sender, e) =>
            {
                if (panelUpdateState != VieweUpdateState.Updated)
                {
                    return;
                }

                int selectedNum = m_NewSelectedIndexList.Count
                    + m_ChangedSelectedIndexList.Count
                    + m_DelSelectedIndexList.Count;

                if (selectedNum == 0)
                {
                    m_UIForm.ShowWarningTip(SettingManager.SyncSelectEmptyTip);
                    return;
                }

                if (!Directory.Exists(SettingManager.setting.localBackupPath))
                {
                    m_UIForm.ShowWarningDialog(SettingManager.PreviewLocalBackupPathEmptyTip);
                    return;
                }

                string tip = "将同步 " + selectedNum + " 个壁纸，具体操作如下：\n" +
                    "从订阅壁纸目录和官方备份目录复制 " + m_NewSelectedIndexList.Count + " 个壁纸到本地备份目录\n" +
                    "从订阅壁纸目录和官方备份目录复制并替换 " + m_ChangedSelectedIndexList.Count + " 个壁纸到本地备份目录\n" +
                    "从本地备份目录删除 " + m_DelSelectedIndexList.Count + " 个壁纸\n" +
                    "操作执行后不可撤回！被替换和删除的壁纸不可恢复！";
                if (Tools.ShowAskDialog(tip, m_UIForm))
                {
                    panelUpdateState = VieweUpdateState.IsUpdating;
                    if (!m_SyncProgressWorker.IsBusy)
                    {
                        m_SyncProgressWorker.RunWorkerAsync();
                        m_ProgressBar.Show();
                    }
                }
            };

            // 同步后台初始化
            m_SyncProgressWorker.WorkerReportsProgress = true;
            m_SyncProgressWorker.DoWork += SyncProgressWorker_DoWork;
            m_SyncProgressWorker.ProgressChanged += SyncProgressWorker_ProgressChanged;

            // 回滚按钮
            rollbackBtn.Click += (sender, e) =>
            {
                if (panelUpdateState != VieweUpdateState.Updated)
                {
                    return;
                }

                int selectedNum = m_NewSelectedIndexList.Count
                    + m_ChangedSelectedIndexList.Count
                    + m_DelSelectedIndexList.Count;

                if (selectedNum == 0)
                {
                    m_UIForm.ShowWarningTip(SettingManager.RollbackSelectEmptyTip);
                    return;
                }

                if (!Directory.Exists(SettingManager.setting.localBackupPath))
                {
                    m_UIForm.ShowWarningDialog(SettingManager.PreviewLocalBackupPathEmptyTip);
                    return;
                }

                string tip = "将撤销更改 " + selectedNum + " 个壁纸，具体操作如下：\n" +
                    "从订阅壁纸目录和官方备份目录删除 " + m_NewSelectedIndexList.Count + " 个壁纸\n" +
                    "从本地备份目录复制并替换 " + m_ChangedSelectedIndexList.Count + " 个壁纸到订阅壁纸目录和官方备份目录\n" +
                    "从本地备份目录复制 " + m_DelSelectedIndexList.Count + " 个壁纸到官方备份目录\n" +
                    "被替换和删除的订阅目录壁纸若未取消订阅，则会被steam恢复！";
                if (Tools.ShowAskWarningAskDialog(tip, m_UIForm))
                {
                    panelUpdateState = VieweUpdateState.IsUpdating;
                    if (!m_RollbackProgressWorker.IsBusy)
                    {
                        m_RollbackProgressWorker.RunWorkerAsync();
                        m_ProgressBar.Show();
                    }
                }
            };

            // 撤销后台初始化
            m_RollbackProgressWorker.WorkerReportsProgress = true;
            m_RollbackProgressWorker.DoWork += RollbackProgressWorker_DoWork;
            m_RollbackProgressWorker.ProgressChanged += RollbackProgressWorker_ProgressChanged;
        }

        public override void UpdatePanel()
        {
            base.UpdatePanel();

            // 避免切换页面后清空列表
            if (panelUpdateState == VieweUpdateState.Updated)
            {
                return;
            }

            InitDataGridView(m_NewGridView, m_NewGridViewFooter);
            InitDataGridView(m_ChangedGridView, m_ChangedGridViewFooter);
            InitDataGridView(m_DelGridView, m_DelGridViewFooter);
        }

        /// <summary>
        /// 所有页面重载
        /// </summary>
        public void WaitForReloadAllPanels()
        {
            m_StorePanel.WaitForReload();
            m_LocalBackupPanel.WaitForReload();
            m_BackupPanel.WaitForReload();

            WaitForReload();
        }
        #endregion 接口

        /// <summary>
        /// 初始化列表UI
        /// </summary>
        private void InitDataGridView(UIDataGridView uiView, UIDataGridViewFooter footer)
        {
            // 这里只初始化了新增列表，还未完善
            uiView.Rows.Clear();
            uiView.Rows[0].Height = SettingManager.PreviewRowsHeight;
            // ID
            uiView.Rows[0].Cells[1].Value = "114514";
            // 名称
            uiView.Rows[0].Cells[2].Value = SettingManager.DataGridViewEmptyTip;
            // 最后更新日期
            uiView.Rows[0].Cells[3].Value = "/";
            // 预览图
            Image image = Image.FromFile(SettingManager.currentDirectoryPath + "Images\\image_1.jpg");
            Bitmap bitmap = new Bitmap(image, SettingManager.PreviewImageSize, SettingManager.PreviewImageSize);
            uiView.Rows[0].Cells[4].Value = bitmap;

            footer.Clear();
        }

        protected override void ClearAllSelectedList()
        {
            base.ClearAllSelectedList();
            m_NewSelectedIndexList.Clear();
            m_ChangedSelectedIndexList.Clear();
            m_DelSelectedIndexList.Clear();
        }

        /// <summary>
        /// 更具已选下标列表更新列表UI的勾选状态
        /// </summary>
        private void UpdateCheckBoxCell(UIDataGridView uiView, List<int> selecetedList)
        {
            DataGridViewCheckBoxCell checkBox;
            for (int i = 0; i < uiView.Rows.Count; i++)
            {
                checkBox = (DataGridViewCheckBoxCell)uiView.Rows[i].Cells[0];
                checkBox.Value = selecetedList.Contains(i);
                checkBox.EditingCellFormattedValue = checkBox.Value;
            }
        }

        /// <summary>
        /// 根据已选下标获取被勾选的壁纸列表
        /// </summary>
        private List<Wallpaper> GetSelectedWallpapers(List<Wallpaper> viewWallpaperList, List<int> selectedIndexList)
        {
            List<Wallpaper> result = new List<Wallpaper>();

            selectedIndexList.Sort();
            for (int i = 0; i < selectedIndexList.Count; i++)
            {
                result.Add(viewWallpaperList[selectedIndexList[i]]);
            }

            return result;
        }

        #region 后台
        /// <summary>
        /// 加载列表的后台
        /// </summary>
        protected override void LoadProgressWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            Thread.Sleep(50);

            // 前面95%进度用于读取壁纸数据以及对比
            while (m_WallpaperLoader.isLoading)
            {
                m_LoadProgressWorker.ReportProgress((int)(m_WallpaperLoader.loadingProgress * 0.95f));
                Thread.Sleep(10);
            }

            m_NewWallpaperList = ((WallpaperChanger)m_WallpaperLoader).GetNewViewList(
                m_EverySwitch.Active,
                m_QuestionableSwitch.Active,
                m_MatureSwitch.Active);
            m_ChangedWallpaperList = ((WallpaperChanger)m_WallpaperLoader).GetChangedViewList(
                m_EverySwitch.Active,
                m_QuestionableSwitch.Active,
                m_MatureSwitch.Active);
            m_DelWallpaperList = ((WallpaperChanger)m_WallpaperLoader).GetDelViewList(
                m_EverySwitch.Active,
                m_QuestionableSwitch.Active,
                m_MatureSwitch.Active);

            // 后面5%进度用于刷新列表，此时progress不再表示进度，而是滚动列表每次刷新按钮的数量
            int progress = 0;
            while (panelUpdateState != VieweUpdateState.Updated)
            {
                m_LoadProgressWorker.ReportProgress(progress);

                progress += 100;
                Thread.Sleep(100);
            }
        }

        /// <summary>
        /// 加载后台同步进度
        /// </summary>
        protected override void LoadProgressWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            int progress = e.ProgressPercentage;
            // 同步壁纸变更比较器的进度
            if (m_WallpaperLoader.isLoading)
            {
                m_ProgressBar.Value = progress;
            }
            // 刷新UI的进度
            else
            {
                List<Wallpaper> wallpaperList;
                UIDataGridView wallpaperGridView;
                UIDataGridViewFooter wallpaperFooter;
                int viewUpdatedProgress = 0;
                int maxNum = 100;
                // 刷新三个列表
                for (int i = 0; i < 3; i++)
                {
                    if (i == 0)
                    {
                        wallpaperList = m_NewWallpaperList;
                        wallpaperGridView = m_NewGridView;
                        wallpaperFooter = m_NewGridViewFooter;
                    }
                    else if (i == 1)
                    {
                        wallpaperList = m_ChangedWallpaperList;
                        wallpaperGridView = m_ChangedGridView;
                        wallpaperFooter = m_ChangedGridViewFooter;
                    }
                    else
                    {
                        wallpaperList = m_DelWallpaperList;
                        wallpaperGridView = m_DelGridView;
                        wallpaperFooter = m_DelGridViewFooter;
                    }

                    // 更新列表
                    maxNum = RefreshUIGridViewCell(wallpaperGridView, wallpaperList, progress, maxNum);
                    if (maxNum > 0)
                    {
                        progress -= wallpaperList.Count;
                        viewUpdatedProgress++;
                        if (maxNum < 100)
                        {
                            progress = 0;
                        }
                    }
                }
                m_ProgressBar.Value = 95 + 5 * viewUpdatedProgress / 3;
            }

            // 加载完成
            if (m_WallpaperLoader.isLoaded && m_ProgressBar.Value >= 100)
            {
                InitInformationGroupBoxs();
                UpdateGridViewFooters();
                m_ProgressBar.Hide();
                m_ProgressBar.Value = 0;
                panelUpdateState = VieweUpdateState.Updated;
            }

        }

        /// <summary>
        /// 刷新列表信息
        /// </summary>
        private int RefreshUIGridViewCell(UIDataGridView gridView, List<Wallpaper> wallpaperList, int index, int maxNum)
        {
            int rowCount = gridView.RowCount;
            int wallpaperCount = wallpaperList.Count;
            int n = 0;
            int i = 0;
            // 增加行数
            if (rowCount < wallpaperCount)
            {
                for (i = rowCount; i < wallpaperCount && i - rowCount < maxNum; i++)
                {
                    gridView.Rows.Add(1);
                }
                if ((i - rowCount) >= n)
                {
                    n = i - rowCount;
                }
            }

            // 逐行设置信息
            for (i = index; i < wallpaperList.Count && i < gridView.RowCount; i++)
            {
                gridView.Rows[i].Height = SettingManager.PreviewRowsHeight;
                gridView.Rows[i].Cells[1].Value = wallpaperList[i].id;
                gridView.Rows[i].Cells[2].Value = wallpaperList[i].title;
                gridView.Rows[i].Cells[3].Value = wallpaperList[i].lastWriteTime;
                gridView.Rows[i].Cells[4].Value = wallpaperList[i].previewImage;
            }
            if ((i - index) >= n)
            {
                n = i - index;
            }

            return maxNum - n;
        }

        /// <summary>
        /// 同步壁纸的后台
        /// </summary>
        private void SyncProgressWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var syncNewList = GetSelectedWallpapers(m_NewWallpaperList, m_NewSelectedIndexList);
            var syncChangedList = GetSelectedWallpapers(m_ChangedWallpaperList, m_ChangedSelectedIndexList);
            var syncDelList = GetSelectedWallpapers(m_DelWallpaperList, m_DelSelectedIndexList);

            string cmd;
            float maxProgress = (syncNewList.Count + syncChangedList.Count + syncDelList.Count) * 1.1f;
            float progress = 0;
            // 复制新壁纸
            for (int i = 0; i < syncNewList.Count; i++)
            {
                cmd = "XCOPY \"" + syncNewList[i].directoryPath + "\" \"" +
                    SettingManager.setting.localBackupPath + syncNewList[i].id + "\\\" /e/y";
                Tools.RunCMD(cmd);

                progress = (i + 1) / maxProgress * 100;
                m_SyncProgressWorker.ReportProgress((int)progress);
                Thread.Sleep(100);
            }

            // 复制并替换变更壁纸
            for (int i = 0; i < syncChangedList.Count; i++)
            {
                cmd = "XCOPY \"" + syncChangedList[i].directoryPath + "\" \"" +
                    SettingManager.setting.localBackupPath + syncChangedList[i].id + "\\\" /e/y";
                Tools.RunCMD(cmd);

                progress = (i + 1 + syncNewList.Count) / maxProgress * 100;
                m_SyncProgressWorker.ReportProgress((int)progress);
                Thread.Sleep(100);
            }

            // 删除旧壁纸
            for (int i = 0; i < syncDelList.Count; i++)
            {
                cmd = "rmdir /s/q \"" + syncDelList[i].directoryPath + "\"";
                Tools.RunCMD(cmd);

                progress = (i + 1 + syncNewList.Count + syncChangedList.Count) / maxProgress * 100;
                m_SyncProgressWorker.ReportProgress((int)progress);
                Thread.Sleep(100);
            }

            Thread.Sleep(100);
            // 进度100只调用一次，所以前面进度达不到100
            m_SyncProgressWorker.ReportProgress(100);
        }

        /// <summary>
        /// 同步后台进度管理
        /// </summary>
        private void SyncProgressWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            int progress = e.ProgressPercentage;
            m_ProgressBar.Value = progress;

            if (progress >= 100)
            {
                m_ProgressBar.Hide();
                WaitForReloadAllPanels();
                UpdatePanel();
            }
        }

        /// <summary>
        /// 撤销更改壁纸的后台
        /// </summary>
        private void RollbackProgressWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var rollbackNewList = GetSelectedWallpapers(m_NewWallpaperList, m_NewSelectedIndexList);
            var rollbackChangedList = GetSelectedWallpapers(m_ChangedWallpaperList, m_ChangedSelectedIndexList);
            var rollbackDelList = GetSelectedWallpapers(m_DelWallpaperList, m_DelSelectedIndexList);

            string cmd;
            float maxProgress = (rollbackNewList.Count + rollbackChangedList.Count + rollbackDelList.Count) * 1.1f;
            float progress;
            // 删除新壁纸（已订阅的壁纸删了steam还会重下）
            for (int i = 0; i < rollbackNewList.Count; i++)
            {
                cmd = "rmdir /s/q \"" + rollbackNewList[i].directoryPath + "\"";
                Tools.RunCMD(cmd);

                progress = (i + 1) / maxProgress * 100;
                m_RollbackProgressWorker.ReportProgress((int)progress);
                Thread.Sleep(100);
            }

            // 复制并替换新壁纸
            for (int i = 0; i < rollbackChangedList.Count; i++)
            {
                cmd = "XCOPY \"" + SettingManager.setting.localBackupPath + 
                    rollbackChangedList[i].id + "\" \"" +
                    rollbackChangedList[i].directoryPath + "\" /e/y";
                Tools.RunCMD(cmd);

                progress = (i + 1 + rollbackNewList.Count) / maxProgress * 100;
                m_RollbackProgressWorker.ReportProgress((int)progress);
                Thread.Sleep(100);
            }

            // 复制旧壁纸到官方备份目录
            for (int i = 0; i < rollbackDelList.Count; i++)
            {
                cmd = "XCOPY \"" + rollbackDelList[i].directoryPath + "\" \"" +
                    SettingManager.setting.backupPath + rollbackDelList[i].id + "\\\" /e/y";
                Tools.RunCMD(cmd);

                progress = (i + 1 + rollbackNewList.Count + rollbackChangedList.Count) / maxProgress * 100;
                m_RollbackProgressWorker.ReportProgress((int)progress);
                Thread.Sleep(100);
            }

            Thread.Sleep(100);
            // 进度100只调用一次，所以前面进度达不到100
            m_RollbackProgressWorker.ReportProgress(100);
        }

        /// <summary>
        /// 撤销更改壁纸后台进度管理
        /// </summary>
        private void RollbackProgressWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            int progress = e.ProgressPercentage;
            m_ProgressBar.Value = progress;

            if (progress >= 100)
            {
                m_ProgressBar.Hide();
                WaitForReloadAllPanels();
                UpdatePanel();
            }
        }
        #endregion 后台

        #region UI事件
        /// <summary>
        /// 左键单击列表
        /// </summary>
        private void DataGridViewCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            if (panelUpdateState <= VieweUpdateState.IsUpdating)
            {
                return;
            }

            List<int> selectedList;
            List<Wallpaper> wallpaperList;
            UIDataGridView gridView = ((UIDataGridView)sender);
            InformationGroupBox informationGroupBox;
            // 区分变更类型
            if (gridView.Name == "newGridView")
            {
                selectedList = m_NewSelectedIndexList;
                wallpaperList = m_NewWallpaperList;
                informationGroupBox = m_newInformationGroupBox;
            }
            else if (gridView.Name == "changedGridView")
            {
                selectedList = m_ChangedSelectedIndexList;
                wallpaperList = m_ChangedWallpaperList;
                informationGroupBox = m_changedInformationGroupBox;
            }
            else
            {
                selectedList = m_DelSelectedIndexList;
                wallpaperList = m_DelWallpaperList;
                informationGroupBox = m_delInformationGroupBox;
            }

            if (e.ColumnIndex == 0 && wallpaperList.Count > 0)
            {
                bool isSelected = !(bool)gridView.Rows[e.RowIndex].Cells[0].EditedFormattedValue;
                DataGridViewCheckBoxCell chekBox = (DataGridViewCheckBoxCell)gridView.Rows[e.RowIndex].Cells[0];
                chekBox.Value = isSelected;
                chekBox.EditingCellFormattedValue = isSelected;

                // 更新下标
                UpdateSelectedRange(selectedList, e.RowIndex, e.RowIndex, isSelected);
            }

            informationGroupBox.Update(wallpaperList[e.RowIndex]);
        }

        /// <summary>
        /// 左键双击列表
        /// </summary>
        private void DataGridViewCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex == 0)
            {
                return;
            }
            if (panelUpdateState <= VieweUpdateState.IsUpdating)
            {
                return;
            }

            List<Wallpaper> wallpaperList;
            UIDataGridView gridView = ((UIDataGridView)sender);
            // 区分变更类型
            if (gridView.Name == "newGridView")
            {
                wallpaperList = m_NewWallpaperList;
            }
            else if (gridView.Name == "changedGridView")
            {
                wallpaperList = m_ChangedWallpaperList;
            }
            else
            {
                wallpaperList = m_DelWallpaperList;
            }

            if (wallpaperList.Count > 0)
            {
                string path = wallpaperList[e.RowIndex].directoryPath;
                // 打开目录
                System.Diagnostics.Process.Start(path);
            }
        }

        protected override void AfterUpdateSelectRange()
        {
            UpdateGridViewFooters();
        }

        private void UpdateGridViewFooters()
        {
            m_NewGridViewFooter["newGridViewID"] = "合计：" + m_NewWallpaperList.Count;
            m_NewGridViewFooter["newGridViewName"] = "(已选：" + m_NewSelectedIndexList.Count + ")";

            m_ChangedGridViewFooter["changedGridViewID"] = "合计：" + m_ChangedWallpaperList.Count;
            m_ChangedGridViewFooter["changedGridViewName"] = "(已选：" + m_ChangedSelectedIndexList.Count + ")";

            m_DelGridViewFooter["DelGridViewID"] = "合计：" + m_DelWallpaperList.Count;
            m_DelGridViewFooter["DelGridViewName"] = "(已选：" + m_DelSelectedIndexList.Count + ")";
        }
        #endregion UI事件
    }
}
