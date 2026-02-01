// Fill out your copyright notice in the Description page of Project Settings.

#pragma once

#include "CoreMinimal.h"
#include "UObject/Interface.h"
#include "MovementStates.generated.h"

UENUM(BlueprintType)
enum EPlayerStates
{
	Normal,
	Stealth,
};

// This class does not need to be modified.
UINTERFACE(MinimalAPI, BlueprintType)
class UMovementStates : public UInterface
{
	GENERATED_BODY()
};

/**
 * 
 */
class AI_UNREAL_API IMovementStates
{
	GENERATED_BODY()

	// Add interface functions to this class. This is the class that will be inherited to implement this interface.
public:
	EPlayerStates CurrentPlayerState;
	
	UFUNCTION(BlueprintCallable, BlueprintImplementableEvent)
	void SetState(EPlayerStates State);
	
	UFUNCTION(BlueprintCallable, BlueprintImplementableEvent)
	EPlayerStates GetState();
};
