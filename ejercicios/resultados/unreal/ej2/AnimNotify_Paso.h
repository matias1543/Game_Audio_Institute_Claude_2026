// Ejercicio 2 (Unreal): Anim Notify de pasos por Physical Material.
// También se puede resolver 100 % en Blueprint (ver README.md); esta es la versión C++.
// Requiere en Project Settings > Physics > Physical Surface: SurfaceType1 = Grass,
// SurfaceType2 = Wood, SurfaceType3 = Metal, y los Physical Materials asignados a los pisos.
#pragma once

#include "CoreMinimal.h"
#include "Animation/AnimNotifies/AnimNotify.h"
#include "Chaos/ChaosEngineInterface.h"
#include "AnimNotify_Paso.generated.h"

class USoundBase;

UCLASS(meta = (DisplayName = "Paso por superficie"))
class MIJUEGO_API UAnimNotify_Paso : public UAnimNotify
{
    GENERATED_BODY()

public:
    virtual void Notify(USkeletalMeshComponent* MeshComp, UAnimSequenceBase* Animation,
                        const FAnimNotifyEventReference& EventReference) override;

    /** Sonido por tipo de superficie (cada uno puede ser un MetaSound con variaciones) */
    UPROPERTY(EditAnywhere, Category = "Audio")
    TMap<TEnumAsByte<EPhysicalSurface>, TObjectPtr<USoundBase>> SonidosPorSuperficie;

    UPROPERTY(EditAnywhere, Category = "Audio")
    TObjectPtr<USoundBase> SonidoPorDefecto;

    /** Hueso del pie desde donde se traza la línea */
    UPROPERTY(EditAnywhere, Category = "Audio")
    FName Hueso = TEXT("foot_l");

    UPROPERTY(EditAnywhere, Category = "Audio")
    float DistanciaTrace = 60.f;
};
