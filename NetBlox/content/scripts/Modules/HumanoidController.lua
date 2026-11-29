--[[

    HumanoidController.lua - handles character movement, creation etc. This is horrible code, please change it by 2028
]]

local HumanoidController = {};

local CoreGui = game:GetService("CoreGui");
local Players = game:GetService("Players");
local RunService = game:GetService("RunService");
local UserInputService = game:GetService("UserInputService");
local CoreReplicatedStorage = game:GetService("CoreReplicatedStorage");

local DebugMode = true;
local HumanoidControllerTextLabel;
local WalkTargetUpdateInterval = 1 / 20;

local CharacterSetWalkToPointEvent = CoreReplicatedStorage:WaitForChild("CharacterSetWalkToPointEvent");

local function SetCameraTargetCharacter(character) 
    local Camera = workspace.MainCamera;
    local Head = character:FindFirstChild("Head");

    if Head == nil then
        warn("The character has no Head, binding the camera to the Torso...");
        Head = character:FindFirstChild("Torso");
    end
    if Head == nil then
        warn("The character has no Torso, binding the camera to the HumanoidRootPart...");
        Head = character:FindFirstChild("HumanoidRootPart");
    end
    if Head == nil then
        warn("The character has no HumanoidRootPart, not binding the camera...");
        return;
    end

    Camera.CameraSubject = character:WaitForChild("Humanoid");
    Camera.CFrame = CFrame.new(Head.Position + Vector3.new(10, 5, 0));
end
local function SetupDebugMode()
    local RobloxGui = CoreGui:WaitForChild("RobloxGui");
    HumanoidControllerTextLabel = Instance.new("TextLabel");

    HumanoidControllerTextLabel.Name = "HumanoidControllerTextLabel";
    HumanoidControllerTextLabel.Size = UDim2.new(0.5, 0, 0.5, 0);
    HumanoidControllerTextLabel.Position = UDim2.new(0, 0, 0, 0);
    HumanoidControllerTextLabel.Parent = RobloxGui;
    HumanoidControllerTextLabel.BackgroundTransparency = 1;
    HumanoidControllerTextLabel.BorderSizePixel = 0;
    HumanoidControllerTextLabel.TextColor3 = Color3.new(1, 1, 1);
    HumanoidControllerTextLabel.Text = "Hehe";
end

HumanoidController.HandleLocalPlayerCharacterAdded = function()
    local LocalPlayer = Players.LocalPlayer;
    LocalPlayer.CharacterAdded:Connect(SetCameraTargetCharacter);

    if LocalPlayer.Character ~= nil then
        SetCameraTargetCharacter(LocalPlayer.Character);
    end
end

HumanoidController.SetupCharacterMovementMap = function()
    _G.CharacterMovementTableMap = {
        Enum.KeyCode.W, Enum.KeyCode.A, Enum.KeyCode.S, Enum.KeyCode.D };
    _G.CharacterMovementTableState = {
        false, false, false, false };
end

HumanoidController.AttachCharacterMovementController = function()
    local walkTargetUpdateElapsed = 0;

    UserInputService.InputBegan:Connect(function(inputObject)
        -- print(inputObject.UserInputType);
        if inputObject.UserInputType == Enum.UserInputType.Keyboard then
            -- print(inputObject.KeyCode);
            for k, v in ipairs(_G.CharacterMovementTableMap) do
                if inputObject.KeyCode == v then
                    _G.CharacterMovementTableState[k] = true;
                    break
                end
            end
        end
    end)
    UserInputService.InputEnded:Connect(function(inputObject)
        if inputObject.UserInputType == Enum.UserInputType.Keyboard then
            for k, v in ipairs(_G.CharacterMovementTableMap) do
                if inputObject.KeyCode == v then
                    _G.CharacterMovementTableState[k] = false;
                    break
                end
            end
        end
    end)
    RunService.Heartbeat:Connect(function(deltaTime)
        if HumanoidControllerTextLabel ~= nil then
            local newtext = "";

            for k, v in ipairs(_G.CharacterMovementTableMap) do
                newtext = newtext .. tostring(v) .. " - " .. tostring(_G.CharacterMovementTableState[k]) .. "\n";
            end

            HumanoidControllerTextLabel.Text = newtext;
        end

        local character = _G.LocalPlayerCached.Character;

        if character == nil then
            return;
        end

        local Humanoid = character:FindFirstChild("Humanoid");
        local HumanoidRootPart = character:FindFirstChild("HumanoidRootPart");
        local MainCamera = workspace.MainCamera;
        
        if Humanoid ~= nil or HumanoidRootPart ~= nil then
            local MainCamera_Position = MainCamera.CFrame.Position;
            local MainCamera_Target = HumanoidRootPart.Position;
            local MainCamera_YRot = math.atan2(MainCamera_Target.Z - MainCamera_Position.Z, MainCamera_Target.X - MainCamera_Position.X);

            local moving_forward = _G.CharacterMovementTableState[1];
            local moving_left = _G.CharacterMovementTableState[2];
            local moving_backward = _G.CharacterMovementTableState[3];
            local moving_right = _G.CharacterMovementTableState[4];

            local totalTranslationX = 0;
            local totalTranslationZ = 0;

            local moved = false;

            if moving_forward then
                totalTranslationX = totalTranslationX + 1 * math.cos(MainCamera_YRot);
                totalTranslationZ = totalTranslationX + 1 * math.sin(MainCamera_YRot);
                moved = true;
            end
            if moving_left then
                totalTranslationX = totalTranslationX + 1 * math.cos(MainCamera_YRot - math.pi / 2);
                totalTranslationZ = totalTranslationX + 1 * math.sin(MainCamera_YRot - math.pi / 2);
                moved = true;
            end
            if moving_backward then
                totalTranslationX = totalTranslationX - 1 * math.cos(MainCamera_YRot);
                totalTranslationZ = totalTranslationX - 1 * math.sin(MainCamera_YRot);
                moved = true;
            end
            if moving_right then
                totalTranslationX = totalTranslationX - 1 * math.cos(MainCamera_YRot - math.pi / 2);
                totalTranslationZ = totalTranslationX - 1 * math.sin(MainCamera_YRot - math.pi / 2);
                moved = true;
            end

            if moved then
                local newWalkTarget = 
                    Vector3.new(MainCamera_Target.X + totalTranslationX * 1000, MainCamera_Target.Y, MainCamera_Target.Z + totalTranslationZ * 1000);
                walkTargetUpdateElapsed = walkTargetUpdateElapsed + deltaTime;
                
                if walkTargetUpdateElapsed >= WalkTargetUpdateInterval then
                    CharacterSetWalkToPointEvent:FireServer(newWalkTarget);
                    walkTargetUpdateElapsed = walkTargetUpdateElapsed % WalkTargetUpdateInterval;
                end
            elseif _G.LastFrame_CharacterMoved and not moved then
                CharacterSetWalkToPointEvent:FireServer(MainCamera_Target);
                walkTargetUpdateElapsed = 0;
            end

            _G.LastFrame_CharacterMoved = moved;
        end
    end)
end

HumanoidController.RequestCharacter = function()
    local CharacterRequestEvent = CoreReplicatedStorage:WaitForChild("CharacterRequestEvent");
    CharacterRequestEvent:FireServer();
end

if DebugMode then
    SetupDebugMode();
end

return HumanoidController;