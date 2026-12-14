# 冰城傳奇三部曲 Steam macOS 繁體中文化

適用於 Steam 843260 的 Intel x64 Unity 2018.4.36f1 版。Apple Silicon 需要 Rosetta。安裝程式檢查必要檔案，無法判斷所有遊戲版本是否相容。

## 自動安裝

1. 關閉遊戲，在 Finder 完整解壓 Bard-ZH-macOS.zip 到遊戲目錄以外的位置。保留整個資料夾供日後移除。
2. 雙擊「安裝繁體中文.command」。程式會搜尋 Steam 遊戲庫，找不到時請選取 TheBardsTaleTrilogy.app 所在的資料夾。
3. 確認終端機列出的遊戲路徑與檔案，按 Enter 安裝。按 Ctrl+C 可在確認前取消。若有其他 BepInEx 模組，請先確認相容性。安裝會將同名檔案移至遊戲目錄的 .bard-zh-install/original，保留其他檔案。
4. 登入 Steam，選擇立即啟動或雙擊桌面的「冰城傳奇三部曲.command」。若桌面已有同名檔或無法建立捷徑，請直接執行遊戲旁的「繁體中文.command」。

安裝不需 sudo，不連網下載程式。可用文字編輯器檢查兩個 .command 入口和 installer.sh。若 macOS 阻擋執行，請先確認下載來源及檔案內容，無須關閉系統安全功能。若同時下載發布者提供的校驗檔，可在下載目錄執行 shasum -a 256 -c Bard-ZH-macOS.zip.sha256。

## 移除與更新

關閉遊戲，雙擊「移除繁體中文.command」，確認後按 Enter。程式依安裝紀錄移出套件檔案、還原備份，並清除本次建立且目標仍相符的捷徑。移出內容保留在遊戲旁的 Bard-ZH-removed.XXXXXX 資料夾，確認後可刪除。其他模組、執行時產生的快取、日誌和空目錄會保留。更新時先移除舊版，再安裝新版。

## 手動安裝

在 Steam 選擇「管理 → 瀏覽本機檔案」，自行備份同名檔案後，把 mod/ 內全部內容（含隱藏檔）複製到 TheBardsTaleTrilogy.app 旁。若已有 BepInEx，請合併目錄並保留其他模組。雙擊「繁體中文.command」。手動安裝沒有自動移除紀錄，需自行還原。

## 啟動

遊戲語言請選 English，中文化使用英文欄位。初次啟動需連網取得 Unity 程式庫並建立 interop，可能需要數分鐘。直接透過 Steam「開始遊戲」仍可執行原版。兩種啟動方式共用設定和存檔。

啟動腳本會建立 GameAssembly.dylib 和 TheBardsTaleTrilogy_Steam_Data 兩個符號連結，只對這次啟動設定 ROSETTA_DISABLE_AOT=1。可在 BepInEx/LogOutput.log 確認翻譯和字型載入。

## 重新打包（開發者）

安裝 .NET 8 SDK，先用 BepInEx 793 執行遊戲產生 interop，再執行 ./macos/build.sh。非預設位置可傳入遊戲資料夾作為第一個參數。腳本使用遊戲旁的 dotnet、BepInEx/core 和 BepInEx/interop 編譯，從 v1.0.1 取用字型和翻譯，修正多行格式並替換 DLL。輸出 macos/Bard-ZH-macOS.zip 及 .sha256，不包含遊戲、interop 或快取。

打包後執行 bash macos/test_installer.sh。測試會解壓 ZIP，使用暫存的 Steam 目錄及模擬啟動腳本，不啟動真正的遊戲。

### 戰鬥翻譯診斷

2.1.0 的 ZHLocalizer.dll 與 combat_translations.txt 請一併更新。遊戲執行期間可在遊戲目錄的 BepInEx/LogOutput.log 搜尋「[Combat]」。Untranslated 表示疑似漏翻，Timeout 表示規則比對逾時。記錄包含原句及可能的角色名稱，每次啟動最多收錄 300 個不同短句。關閉遊戲後請在下次啟動前保存需要的片段。

開發時在專案根目錄執行 `dotnet run --project tests` 可用 .NET 8 驗證戰鬥字典。
