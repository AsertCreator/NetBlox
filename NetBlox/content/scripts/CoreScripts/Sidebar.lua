-- gui version A (sidebar one)

local UserInputService = game:GetService("UserInputService");
local SoundService = game:GetService("SoundService");
local CoreGui = game:GetService("CoreGui");

local RobloxGui = CoreGui:FindFirstChild("RobloxGui");
local Sidebar = Instance.new("Frame");
local BlackOut = Instance.new("Frame");
local TopbarFrame = Instance.new("Frame");
local ChatContainerFrame = Instance.new("Frame");
local TextField = Instance.new("TextBox");

BlackOut.Name = "NBGBlackOut";
BlackOut.Parent = RobloxGui;
BlackOut.Position = UDim2.new(0, 0, 0, 0);
BlackOut.Size = UDim2.new(1, 0, 1, 0);
BlackOut.BackgroundColor3 = Color3.new(0, 0, 0);
BlackOut.BackgroundTransparency = 0.6;
BlackOut.ZIndex = 0;
BlackOut.Visible = false;
BlackOut.BorderSizePixel = 0;

ChatContainerFrame.Name = "NBGChatContainerFrame";
ChatContainerFrame.Parent = RobloxGui;
ChatContainerFrame.Position = UDim2.new(0, 0, 0, 30);
ChatContainerFrame.Size = UDim2.new(0.25, 0, 0.2, 0);
ChatContainerFrame.BackgroundColor3 = Color3.new(0.1, 0.1, 0.1);
ChatContainerFrame.BackgroundTransparency = 0.75;
ChatContainerFrame.ZIndex = 1;
ChatContainerFrame.Visible = true;
ChatContainerFrame.BorderSizePixel = 0;

Sidebar.Name = "NBGSidebar";
Sidebar.Parent = RobloxGui;
Sidebar.Position = UDim2.new(0, 0, 0, 30);
Sidebar.Size = UDim2.new(0, 400, 1, -30);
Sidebar.BackgroundColor3 = Color3.new(0.2, 0.2, 0.2);
Sidebar.BackgroundTransparency = 0.005;
Sidebar.ZIndex = 3;
Sidebar.Visible = false;
Sidebar.BorderSizePixel = 0;

-- TextField.Name = "NBGTextField";
-- TextField.Parent = RobloxGui;
-- TextField.Position = UDim2.new(0.25, 0, 0.5, 0);
-- TextField.Size = UDim2.new(0, 400, 0, 30);
-- TextField.BackgroundColor3 = Color3.new(0.2, 0.2, 0.2);
-- TextField.BackgroundTransparency = 0.005;
-- TextField.ZIndex = 3;
-- TextField.Visible = true;

TopbarFrame.Name = "NBGTopbar";
TopbarFrame.Parent = RobloxGui;
TopbarFrame.Position = UDim2.new(0, 0, 0, 0);
TopbarFrame.Size = UDim2.new(1, 0, 0, 30);
TopbarFrame.BackgroundColor3 = Color3.new(0.1, 0.1, 0.1);
TopbarFrame.BackgroundTransparency = 0.5;
TopbarFrame.BorderSizePixel = 0;

-- here we init Sidebar

local TitleLabel = Instance.new("TextLabel");
TitleLabel.Parent = Sidebar;
TitleLabel.Position = UDim2.new(0, 30, 0, 0);
TitleLabel.Size = UDim2.new(1, -60, 0, 70);
TitleLabel.TextSize = TitleLabel.TextSize * 1.25;
TitleLabel.BackgroundColor3 = Color3.new(1, 1, 1);
TitleLabel.TextColor3 = Color3.new(1, 1, 1);
TitleLabel.TextXAlignment = Enum.TextXAlignment.Left;
TitleLabel.Text = game.Name;
TitleLabel.BackgroundTransparency = 1;
TitleLabel.BorderSizePixel = 0;

local AuthorLabel = Instance.new("TextLabel");
AuthorLabel.Parent = Sidebar;
AuthorLabel.Position = UDim2.new(0, 30, 0, 10);
AuthorLabel.Size = UDim2.new(1, -60, 0, 100);
AuthorLabel.TextSize = TitleLabel.TextSize * 0.75;
AuthorLabel.BackgroundColor3 = Color3.new(1, 1, 1);
AuthorLabel.TextColor3 = Color3.new(1, 1, 1);
AuthorLabel.TextXAlignment = Enum.TextXAlignment.Left;
AuthorLabel.Text = "by some guy";
AuthorLabel.BackgroundTransparency = 1;
AuthorLabel.BorderSizePixel = 0;

local ExitButton = Instance.new("TextButton");
ExitButton.Parent = Sidebar;
ExitButton.Position = UDim2.new(0, 30, 0, 60 + 40 * 1);
ExitButton.Size = UDim2.new(1, -60, 0, 35);
ExitButton.BackgroundColor3 = Color3.new(1, 1, 1);
ExitButton.TextColor3 = Color3.new(1, 1, 1);
ExitButton.BackgroundTransparency = 0.7;
ExitButton.Text = "Leave the game";
ExitButton.MouseButton1Click:Connect(function()
	Sidebar.Visible = false;
	BlackOut.Visible = false;

	game:Shutdown();
end)
ExitButton.BorderSizePixel = 0;

local ResetButton = Instance.new("TextButton");
ResetButton.Parent = Sidebar;
ResetButton.Position = UDim2.new(0, 30, 0, 60 + 40 * 2);
ResetButton.Size = UDim2.new(1, -60, 0, 35);
ResetButton.BackgroundColor3 = Color3.new(1, 1, 1);
ResetButton.TextColor3 = Color3.new(1, 1, 1);
ResetButton.BackgroundTransparency = 0.7;
ResetButton.Text = "Reset character";
ResetButton.MouseButton1Click:Connect(function() -- how do i debug this 😭
	local HumanoidController = require(CoreGui.Modules.HumanoidController);
    HumanoidController.ResetCharacter();
end)
ResetButton.BorderSizePixel = 0;

local CloseButton = Instance.new("TextButton");
CloseButton.Parent = Sidebar;
CloseButton.Position = UDim2.new(0, 30, 0, 60 + 40 * 3);
CloseButton.Size = UDim2.new(1, -60, 0, 35);
CloseButton.BackgroundColor3 = Color3.new(1, 1, 1);
CloseButton.TextColor3 = Color3.new(1, 1, 1);
CloseButton.BackgroundTransparency = 0.7;
CloseButton.Text = "Close sidebar";
CloseButton.MouseButton1Click:Connect(function()
	Sidebar.Visible = false;
	BlackOut.Visible = false;
end)
CloseButton.BorderSizePixel = 0;

local MuteButton = Instance.new("TextButton");
MuteButton.Parent = Sidebar;
MuteButton.Position = UDim2.new(0, 30, 0, 60 + 40 * 4);
MuteButton.Size = UDim2.new(1, -60, 0, 35);
MuteButton.BackgroundColor3 = Color3.new(1, 1, 1);
MuteButton.TextColor3 = Color3.new(1, 1, 1);
MuteButton.BackgroundTransparency = 0.7;
MuteButton.Text = "Mute ambient sounds";
MuteButton.MouseButton1Click:Connect(function()
	if SoundService.EnableBirdAmbient then
		MuteButton.Text = "Unmute ambient sounds"
	else
		MuteButton.Text = "Mute ambient sounds"
	end;
	SoundService.EnableBirdAmbient = not SoundService.EnableBirdAmbient;
end)
MuteButton.BorderSizePixel = 0;

local VersionText = Instance.new("TextLabel");
VersionText.Parent = Sidebar;
VersionText.Position = UDim2.new(0, 0, 1, -35);
VersionText.Size = UDim2.new(1, 0, 0, 35);
VersionText.TextColor3 = Color3.new(1, 1, 1);
VersionText.Text = "NetBlox Something Generation 2";
VersionText.BackgroundTransparency = 1;
VersionText.BorderSizePixel = 0;

-- here we stop init Sidebar

local MenuButton = Instance.new("ImageButton");
MenuButton.Parent = TopbarFrame;
MenuButton.Position = UDim2.new(0, 0, 0, 0);
MenuButton.Size = UDim2.new(0, 30, 0, 30);
MenuButton.Image = "rbxasset://textures/menu.png";
MenuButton.ZIndex = 4;
MenuButton.MouseButton1Click:Connect(function()
	TitleLabel.Text = game.Name; -- lol
	Sidebar.Visible = not Sidebar.Visible;
	BlackOut.Visible = Sidebar.Visible;
end)
MenuButton.BackgroundTransparency = 1;
MenuButton.BorderSizePixel = 0;

local PlayerName = Instance.new("TextLabel");
PlayerName.Parent = TopbarFrame;
PlayerName.Position = UDim2.new(0, 33, 0, 0);
PlayerName.Size = UDim2.new(0, 150, 1, 0);
PlayerName.TextXAlignment = Enum.TextXAlignment.Left;
PlayerName.TextColor3 = Color3.new(1, 1, 1);
PlayerName.ZIndex = 4;
PlayerName.BackgroundTransparency = 1;
PlayerName.BorderSizePixel = 0;

local PlayerType = Instance.new("TextLabel");
PlayerType.Parent = TopbarFrame;
PlayerType.Position = UDim2.new(0, 153, 0, 0);
PlayerType.Size = UDim2.new(0, 150, 1, 0);
PlayerType.TextXAlignment = Enum.TextXAlignment.Left;
PlayerType.TextColor3 = Color3.new(0.75, 0.75, 0.75);
PlayerType.ZIndex = 4;
PlayerType.BackgroundTransparency = 1;
PlayerType.BorderSizePixel = 0;