#include "Puerta.h"
#include "Components/AudioComponent.h"
#include "Components/StaticMeshComponent.h"

APuerta::APuerta()
{
    PrimaryActorTick.bCanEverTick = true;

    Raiz = CreateDefaultSubobject<USceneComponent>(TEXT("Raiz"));
    RootComponent = Raiz;

    Hoja = CreateDefaultSubobject<UStaticMeshComponent>(TEXT("Hoja"));
    Hoja->SetupAttachment(Raiz);

    Audio = CreateDefaultSubobject<UAudioComponent>(TEXT("Audio"));
    Audio->SetupAttachment(Hoja);
    Audio->bAutoActivate = false;
}

void APuerta::Alternar(float Velocidad)
{
    Velocidad = FMath::Clamp(Velocidad, 0.f, 1.f);
    bAbierta = !bAbierta;
    AnguloObjetivo = bAbierta ? AnguloAbierta : 0.f;

    // Más velocidad = la puerta se mueve más rápido y el chirrido es más corto y agudo
    VelocidadGrados = FMath::Lerp(45.f, 240.f, Velocidad);

    if (!SonidoPuerta) return;

    Audio->SetSound(SonidoPuerta);
    Audio->SetFloatParameter(TEXT("Velocidad"), Velocidad);
    Audio->Play();

    if (!bAbierta)
    {
        // El MetaSound agrega el golpe del marco al recibir este trigger
        Audio->SetTriggerParameter(TEXT("Cerrar"));
    }
}

void APuerta::Tick(float DeltaTime)
{
    Super::Tick(DeltaTime);

    if (!FMath::IsNearlyEqual(AnguloActual, AnguloObjetivo, 0.1f))
    {
        AnguloActual = FMath::FInterpConstantTo(AnguloActual, AnguloObjetivo, DeltaTime, VelocidadGrados);
        Hoja->SetRelativeRotation(FRotator(0.f, AnguloActual, 0.f));
    }
}
