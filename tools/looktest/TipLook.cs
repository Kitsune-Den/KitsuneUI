// Does the popup tip line ("Your backpack is full", mods' warnings) stay where it is?
// A look at it in a real game client, with nobody at the keyboard.
//
// A second, tiny mod that lives only in the test client's own data folder, never in a
// KitsuneUI zip. With KITSUNE_TIP_LOOK set to a folder it:
//   starts a single-player world (Navezgane / KitsuneTipLook) from the main menu,
//   presses "spawn" and makes the player untouchable at noon,
//   shows one-line, two-line and three-line tips, at once and queued,
//   then sets the interaction prompt ("press E to ...") a few times,
//   reads on every frame where each label really is (its NGUI transform) next to where
//   its XML puts it, and saves a picture for each step,
//   writes what it saw to look.log, and quits the game.
// Without KITSUNE_TIP_LOOK it does nothing at all. Run it with tools/look-tooltip.sh.
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace KitsuneTipLook
{
    public class KitsuneTipLookMod : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            string dir = Environment.GetEnvironmentVariable("KITSUNE_TIP_LOOK");
            if (string.IsNullOrEmpty(dir) || GameManager.IsDedicatedServer) return;
            Directory.CreateDirectory(dir);
            ModEvents.MainMenuOpened.RegisterHandler(OnMenu);
            var go = new GameObject("KitsuneTipLook");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<Look>().Dir = dir;
            Log.Out($"[KitsuneTipLook] armed: pictures go to {dir}");
        }

        private static void OnMenu(ref ModEvents.SMainMenuOpenedData _data) { Look.MenuOpen = true; }
    }

    // One label on screen: where it is, where its XML says it should be, how tall it is.
    public class Probe
    {
        private const BindingFlags All = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        public readonly string Name;
        public readonly XUiView View;
        private readonly object label;

        // since the test began
        public float MinY = float.MaxValue, MaxY = float.MinValue;
        // since the step began
        public float StepMinY, StepMaxY;
        public int StepMaxHeight, StepMaxLines, StepFrames;

        public Probe(string name, XUiController window)
        {
            Name = name;
            View = window?.GetChildById("lblText")?.ViewComponent;
            if (View == null) return;
            for (Type t = View.GetType(); t != null && label == null; t = t.BaseType)
                label = t.GetField("label", All | BindingFlags.DeclaredOnly)?.GetValue(View);
            StartStep();
        }

        public bool Found => View != null && label != null;
        public float Y => View.UiTransform.localPosition.y;
        public int XmlY => View.PaddedPosition.y;
        private object Get(string n) => label.GetType().GetProperty(n, All)?.GetValue(label, null);
        public int Height => Convert.ToInt32(Get("height"));
        public int Width => Convert.ToInt32(Get("width"));
        public int Lines
        {
            get
            {
                string shown = Get("processedText") as string ?? "";
                if (shown.Length == 0) return 0;
                int n = 1;
                foreach (char c in shown) if (c == '\n') n++;
                return n;
            }
        }

        public void StartStep()
        {
            StepMinY = float.MaxValue; StepMaxY = float.MinValue;
            StepMaxHeight = 0; StepMaxLines = 0; StepFrames = 0;
        }

        public void Sample()
        {
            float y = Y;
            if (y < MinY) MinY = y;
            if (y > MaxY) MaxY = y;
            if (y < StepMinY) StepMinY = y;
            if (y > StepMaxY) StepMaxY = y;
            int h = Height; if (h > StepMaxHeight) StepMaxHeight = h;
            int l = Lines; if (l > StepMaxLines) StepMaxLines = l;
            StepFrames++;
        }

        public string Facts()
        {
            return $"{Name} label: overflow {Get("overflowMethod")}, wrap width {Get("overflowWidth")}, pivot {Get("pivot")}, font {Get("fontSize")}, XML size {View.Size.x}x{View.Size.y}, XML y {XmlY}, on screen at y {Y:F0}";
        }

        public string Step()
        {
            return $"y {StepMinY:F0} to {StepMaxY:F0} (XML says {XmlY}), up to {StepMaxLines} line(s), {Width}x{StepMaxHeight}, {StepFrames} frames";
        }
    }

    public class Look : MonoBehaviour
    {
        public static bool MenuOpen;
        public string Dir;

        private const string TwoLines = "This tooltip is long enough to need two lines on the screen, so the game has to wrap it and make the line taller than it was before.";
        private const string ThreeLines = "This tooltip is longer still and needs three lines on the screen: the first line fills up, the second line fills up as well, and only then does the third line begin, which is more than any tooltip the game itself shows in English but not more than a mod warning in a longer language.";

        private float started;
        private bool done;
        private int shot;
        private Probe tip, prompt;
        private readonly StringBuilder log = new StringBuilder();

        private void Start()
        {
            started = Time.realtimeSinceStartup;
            StartCoroutine(Run());
        }

        private void Update()
        {
            // Whatever goes wrong, never leave the game sitting open.
            if (done || Time.realtimeSinceStartup - started < 600f) return;
            Say("GAVE UP: 10 minutes passed");
            Finish("timeout");
        }

        // After the game's own UI update of this frame.
        private void LateUpdate()
        {
            try
            {
                if (tip != null && tip.Found) tip.Sample();
                if (prompt != null && prompt.Found) prompt.Sample();
            }
            catch { }
        }

        private void Say(string line)
        {
            Log.Out("[KitsuneTipLook] " + line);
            log.AppendLine(line);
            try { File.WriteAllText(Path.Combine(Dir, "look.log"), log.ToString()); } catch { }
        }

        private void Finish(string how)
        {
            if (done) return;
            done = true;
            StopAllCoroutines();
            try { File.WriteAllText(Path.Combine(Dir, "done.txt"), how); } catch { }
            Application.Quit();
        }

        private static bool MenuReady()
        {
            if (MenuOpen) return true;
            var ui = LocalPlayerUI.primaryUI;
            return ui != null && XUiC_MainMenu.ID != "" && ui.windowManager.IsWindowOpen(XUiC_MainMenu.ID);
        }

        private static string ModLine(string name)
        {
            Mod m = ModManager.GetMod(name);
            return name + ": " + (m == null ? "NOT LOADED" : m.VersionString + " from " + m.Path);
        }

        // One step: let it run for `seconds`, with a picture a little before the end.
        private IEnumerator Step(Probe p, string what, float seconds)
        {
            p.StartStep();
            yield return new WaitForSecondsRealtime(seconds * 0.7f);
            yield return new WaitForEndOfFrame();
            string file = $"s{++shot:00}.png";
            ScreenCapture.CaptureScreenshot(Path.Combine(Dir, file));
            yield return new WaitForSecondsRealtime(seconds * 0.3f);
            Say($"{file} {what}: {p.Step()}");
        }

        private IEnumerator Run()
        {
            Say("waiting for the main menu");
            float menuWait = 0f;
            while (!MenuReady())
            {
                menuWait += Time.unscaledDeltaTime;
                if (menuWait > 120f) { Finish("no main menu"); yield break; }
                var first = LocalPlayerUI.primaryUI;
                // The game can sit behind its Discord login window for as long as nobody answers
                // in the Discord app. Shut after a few seconds, as its own buttons shut it.
                if (menuWait > 5f && first != null && XUiC_DiscordLogin.ID != "" && first.windowManager.IsWindowOpen(XUiC_DiscordLogin.ID))
                {
                    Say("closing the Discord login window");
                    first.windowManager.Close(XUiC_DiscordLogin.ID);
                    first.windowManager.Open(XUiC_MainMenu.ID, true);
                }
                yield return null;
            }
            yield return new WaitForSecondsRealtime(4f);
            Say("game: " + Constants.cVersionInformation.LongString);
            foreach (string name in new[] { "KitsuneUI", "KitsuneUI_Settings", "KitsuneUI_Sundown" }) Say(ModLine(name));

            // What the New Game screen does, for a world that ships with the game.
            GamePrefs.Set(EnumGamePrefs.GameWorld, "Navezgane");
            GamePrefs.Set(EnumGamePrefs.GameName, "KitsuneTipLook");
            var where = PathAbstractions.WorldsSearchPaths.GetLocation("Navezgane");
            GamePrefs.Set(EnumGamePrefs.GameWorldLocationType, (int)where.Type);
            string options = GameIO.GetSaveGameDir() + "/gameOptions.sdf";
            if (File.Exists(options)) GamePrefs.Instance.Load(options);
            GamePrefs.Set(EnumGamePrefs.GameMode, "GameModeSurvival");
            GamePrefs.Set(EnumGamePrefs.EnemySpawnMode, false);
            var err = SingletonMonoBehaviour<ConnectionManager>.Instance.StartServers("", true);
            Say("starting Navezgane / KitsuneTipLook: " + err);
            if (err != NetworkConnectionError.NoError) { Finish("could not start"); yield break; }

            // The spawn screen, then the player.
            EntityPlayerLocal me;
            World world;
            while (true)
            {
                var ui = LocalPlayerUI.primaryUI;
                if (ui != null && XUiC_SpawnSelectionWindow.ID != "" && ui.windowManager.IsWindowOpen(XUiC_SpawnSelectionWindow.ID))
                {
                    GameManager.Instance.canSpawnPlayer = true;
                    ui.windowManager.Close(XUiC_SpawnSelectionWindow.ID);
                    Say("pressed spawn");
                }
                world = GameManager.Instance.World;
                me = world != null ? world.GetPrimaryPlayer() : null;
                if (me != null && me.Spawned) break;
                yield return null;
            }
            Say("player is in the world at " + me.position.ToString("F1"));
            me.IsGodMode.Value = true;
            me.Buffs.AddBuff("god");
            world.SetTimeJump(12000uL, true);
            yield return new WaitForSecondsRealtime(6f);

            LocalPlayerUI myUi = LocalPlayerUI.GetUIForPlayer(me);
            tip = new Probe("tip", myUi.xui.GetChildByType<XUiC_PopupToolTip>());
            prompt = new Probe("prompt", myUi.xui.GetChildByType<XUiC_InteractionPrompt>());
            if (!tip.Found || !prompt.Found) { Say($"labels not found: tip {tip.Found}, prompt {prompt.Found}"); Finish("no labels"); yield break; }
            Say(tip.Facts());
            Say(prompt.Facts());

            // ---- popup tips ----
            yield return Step(tip, "the game's own tip of a new game, 3 s", 3f);
            for (int i = 1; i <= 3; i++)
            {
                GameManager.ShowTooltip(me, $"One line tooltip number {i}.", true, false, 0f);
                yield return Step(tip, $"one line, shown at once ({i} of 3)", 4.5f);
            }
            GameManager.ShowTooltip(me, TwoLines, true, false, 0f);
            yield return Step(tip, "two lines, shown at once", 4.5f);
            GameManager.ShowTooltip(me, "One line again after the long one.", true, false, 0f);
            yield return Step(tip, "one line after the two", 4.5f);
            GameManager.ShowTooltip(me, "A queued tooltip, the first of two.", false, false, 0f);
            GameManager.ShowTooltip(me, "A queued tooltip, the second of two.", false, false, 0f);
            yield return Step(tip, "two queued one-line tips and the game's own, 17 s", 17f);
            GameManager.ShowTooltip(me, ThreeLines, true, false, 0f);
            yield return Step(tip, "three lines, shown at once", 4.5f);
            GameManager.ShowTooltip(me, "The last one line tooltip.", true, false, 0f);
            yield return Step(tip, "one line at the end", 4.5f);

            // ---- the interaction prompt ----
            string[] prompts =
            {
                "Press <E> to open the door",
                "Press <E> to search the kitchen cabinet",
                "Press <E> to open the door",
                "Press <E> to pick up the item, or hold <E> for more that you can do with it, which is a prompt long enough that it needs a second line on the screen to fit",
                "Press <E> to talk",
                "Press <E> to open the door",
            };
            for (int i = 0; i < prompts.Length; i++)
            {
                XUiC_InteractionPrompt.SetText(myUi, prompts[i]);
                yield return Step(prompt, $"prompt {i + 1} of {prompts.Length} ({prompts[i].Length} characters)", 1.5f);
            }
            XUiC_InteractionPrompt.SetText(myUi, "");

            float tipMoved = tip.MaxY - tip.MinY, promptMoved = prompt.MaxY - prompt.MinY;
            Say($"TIP LINE: y from {tip.MinY:F0} to {tip.MaxY:F0}, moved {tipMoved:F0}: {(tipMoved < 1f ? "STAYED" : "MOVED")}");
            Say($"PROMPT: y from {prompt.MinY:F0} to {prompt.MaxY:F0}, moved {promptMoved:F0}: {(promptMoved < 1f ? "STAYED" : "MOVED")}");
            Finish(tipMoved < 1f && promptMoved < 1f ? "stayed" : "moved");
        }
    }
}
