// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class AI_Unreal : ModuleRules
{
	public AI_Unreal(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"AI_Unreal",
			"AI_Unreal/Variant_Platforming",
			"AI_Unreal/Variant_Platforming/Animation",
			"AI_Unreal/Variant_Combat",
			"AI_Unreal/Variant_Combat/AI",
			"AI_Unreal/Variant_Combat/Animation",
			"AI_Unreal/Variant_Combat/Gameplay",
			"AI_Unreal/Variant_Combat/Interfaces",
			"AI_Unreal/Variant_Combat/UI",
			"AI_Unreal/Variant_SideScrolling",
			"AI_Unreal/Variant_SideScrolling/AI",
			"AI_Unreal/Variant_SideScrolling/Gameplay",
			"AI_Unreal/Variant_SideScrolling/Interfaces",
			"AI_Unreal/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
