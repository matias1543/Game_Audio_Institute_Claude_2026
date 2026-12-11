#include "AnimNotify_Paso.h"
#include "Components/SkeletalMeshComponent.h"
#include "Kismet/GameplayStatics.h"
#include "PhysicalMaterials/PhysicalMaterial.h"
#include "Engine/World.h"

void UAnimNotify_Paso::Notify(USkeletalMeshComponent* MeshComp, UAnimSequenceBase* Animation,
                              const FAnimNotifyEventReference& EventReference)
{
    Super::Notify(MeshComp, Animation, EventReference);
    if (!MeshComp) return;

    UWorld* Mundo = MeshComp->GetWorld();
    if (!Mundo) return;

    const FVector Inicio = MeshComp->GetSocketLocation(Hueso) + FVector(0.f, 0.f, 20.f);
    const FVector Fin = Inicio - FVector(0.f, 0.f, DistanciaTrace);

    FCollisionQueryParams Params(SCENE_QUERY_STAT(PasoTrace), false, MeshComp->GetOwner());
    Params.bReturnPhysicalMaterial = true;   // imprescindible para leer la superficie

    USoundBase* Sonido = SonidoPorDefecto;
    FVector Lugar = Inicio;

    FHitResult Hit;
    if (Mundo->LineTraceSingleByChannel(Hit, Inicio, Fin, ECC_Visibility, Params))
    {
        Lugar = Hit.ImpactPoint;
        const EPhysicalSurface Superficie = UPhysicalMaterial::DetermineSurfaceType(Hit.PhysMaterial.Get());
        if (const TObjectPtr<USoundBase>* Encontrado = SonidosPorSuperficie.Find(Superficie))
        {
            Sonido = *Encontrado;
        }
    }

    if (Sonido)
    {
        // En el editor de animación (preview) no hay mundo de juego: PlaySoundAtLocation igual funciona
        UGameplayStatics::PlaySoundAtLocation(MeshComp, Sonido, Lugar);
    }
}
