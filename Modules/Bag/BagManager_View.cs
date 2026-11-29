using ImGuiNET;
using System.Numerics;

namespace POECraftMaster.Modules.Bag;

public sealed partial class BagManager
{
    private IntPtr _grid;
    private IntPtr _selectedGrid;

    public void InitializeImages(Func<string, IntPtr> loadImage)
    {
        _grid = loadImage("Sprites/Grid.png");
        _selectedGrid = loadImage("Sprites/GridSelected.png");
    }

    public void RenderSelection(string id, int[]? rejectedIndices = null)
    {
        bool[] selection = _selection;
        if (selection.Length != SlotCount)
            throw new ArgumentException("背包选择数组长度无效。", nameof(selection));
        int[] rejectedSlots = rejectedIndices ?? [];
        ImGui.PushID(id);
        ImGui.Text("背包选择：12 列 × 5 行");
        float cell = Math.Clamp((ImGui.GetContentRegionAvail().X - 11 * 3) / BagManager.Columns, 18, 44);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(3));
        for (int row = 0; row < BagManager.Rows; row++)
        {
            for (int column = 0; column < BagManager.Columns; column++)
            {
                if (column != 0) ImGui.SameLine();
                int slot = BagManager.Instance.GetSlot(column, row);
                global::System.Numerics.Vector2 position = ImGui.GetCursorScreenPos();
                if (ImGui.InvisibleButton($"slot{slot}", new Vector2(cell))) selection[slot] = !selection[slot];
                ImGui.GetWindowDrawList().AddImage(selection[slot] ? _selectedGrid : _grid,
                    position, position + new Vector2(cell), Vector2.Zero, Vector2.One,
                    ImGui.GetColorU32(new Vector4(1, 1, 1, 1)));
                bool rejected = rejectedSlots.Contains(slot);
                if (rejected)
                {
                    ImGui.GetWindowDrawList().AddRectFilled(position, position + new Vector2(cell),
                        ImGui.GetColorU32(new Vector4(1f, 0.05f, 0.05f, 0.4f)));
                    ImGui.GetWindowDrawList().AddRect(position + Vector2.One,
                        position + new Vector2(cell - 1), ImGui.GetColorU32(new Vector4(1f, 0.15f, 0.15f, 1f)),
                        0f, ImDrawFlags.None, 2f);
                }
                if (ImGui.IsItemHovered()) ImGui.SetTooltip($"第 {column + 1} 列，第 {row + 1} 行（编号 {slot + 1}）"
                    + (rejected ? "\n稀有度不是魔法，已跳过制作。" : ""));
            }
        }
        ImGui.PopStyleVar();
        if (ImGui.Button("全选")) Array.Fill(selection, true);
        ImGui.SameLine();
        if (ImGui.Button("清空")) Array.Fill(selection, false);
        ImGui.SameLine();
        ImGui.Text($"已选 {selection.Count(selected => selected)} 格");
        if (rejectedSlots.Length > 0)
            ImGui.TextColored(new Vector4(1f, 0.3f, 0.3f, 1f),
                $"红色格子：非魔法物品，已跳过 {rejectedSlots.Length} 格。重新开始任务后重新检测。");

        ImGui.PopID();
    }
}
