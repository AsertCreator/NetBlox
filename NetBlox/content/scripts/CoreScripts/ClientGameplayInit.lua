local CoreGui = game:GetService("CoreGui");
local Players = game:GetService("Players");
local ScriptContext = game:GetService("ScriptContext");
local PlatformService = game:GetService("PlatformService");
local RobloxGui = CoreGui.RobloxGui;

local Modules = CoreGui.Modules;
local HumanoidController = require(Modules.HumanoidController);

local function WaitForLocalPlayer()
    while Players.LocalPlayer == nil do
        wait()
    end
    _G.LocalPlayerCached = Players.LocalPlayer;
end

WaitForLocalPlayer();
HumanoidController.SetupCharacterMovementMap();
HumanoidController.HandleLocalPlayerCharacterAdded();
HumanoidController.AttachCharacterMovementController();

HumanoidController.RequestCharacter();

--[[

function SpawnWindow(id, name, position, size, anchor)
    if (RobloxGui:FindFirstChild(id) ~= nil) then
        return;
    end

    local RobloxGuiFrame = Instance.new("Frame");

    RobloxGuiFrame.Name = id;
    RobloxGuiFrame.Parent = RobloxGui;
    RobloxGuiFrame.AnchorPoint = anchor;
    RobloxGuiFrame.Position = position;
    RobloxGuiFrame.Size = size;
    RobloxGuiFrame.BorderSizePixel = 1;
    RobloxGuiFrame.BackgroundColor3 = Color3.new(0.1, 0.1, 0.13);
    RobloxGuiFrame.BackgroundTransparency = 0.2;

    return RobloxGuiFrame;
end

]]