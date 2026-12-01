local CoreGui = game:GetService("CoreGui");
local ScriptContext = game:GetService("ScriptContext");
local PlatformService = game:GetService("PlatformService");
local CoreReplicatedStorage = game:GetService("CoreReplicatedStorage");
local RobloxGui = CoreGui.RobloxGui;

local Modules = CoreGui.Modules;
local HumanoidMaker = require(Modules.HumanoidMaker);

-- Character management

local function HandleCharacterRequest(player)
    if player.Character ~= nil then
        return;
    end

    local humanoid = HumanoidMaker.CreateHumanoidForPlayer(player);
    humanoid.Name = player.Name;
    humanoid.Parent = workspace;

    humanoid:PivotTo(CFrame.new(0, 60, 0))

    player.Character = humanoid;
end
local function HandleCharacterResetRequest(player)
    if player.Character ~= nil then
        return;
    end

    local Humanoid = player.Character:FindFirstChild("Humanoid");
    Humanoid.Health = 0;

    player.Character:BreakJoints();
    
    local descendants = player.Character:GetDescendants();

    for i, v in ipairs(descendants) do
        if v:IsA("BasePart") then
            v.CanCollide = true;
        end
        if v.Name == "HumanoidRootPart" then
            v.CanCollide = false;
        end
    end
end
local function HandleCharacterSetWalkToPoint(player, walkToPoint)
    if player.Character == nil then
        return;
    end

    local humanoid = player.Character:FindFirstChild("Humanoid");

    if humanoid == nil then
        return;
    end

    humanoid.WalkToPoint = walkToPoint;
end

local CharacterResetEvent = Instance.new("RemoteEvent");
CharacterResetEvent.Name = "CharacterResetEvent";
CharacterResetEvent.Parent = CoreReplicatedStorage;
CharacterResetEvent.OnServerEvent:Connect(HandleCharacterResetRequest);

local CharacterRequestEvent = Instance.new("RemoteEvent");
CharacterRequestEvent.Name = "CharacterRequestEvent";
CharacterRequestEvent.Parent = CoreReplicatedStorage;
CharacterRequestEvent.OnServerEvent:Connect(HandleCharacterRequest);

local CharacterSetWalkToPointEvent = Instance.new("RemoteEvent");
CharacterSetWalkToPointEvent.Name = "CharacterSetWalkToPointEvent";
CharacterSetWalkToPointEvent.Parent = CoreReplicatedStorage;
CharacterSetWalkToPointEvent.OnServerEvent:Connect(HandleCharacterSetWalkToPoint);