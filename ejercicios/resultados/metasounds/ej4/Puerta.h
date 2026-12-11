// Ejercicio 4 (MetaSounds y C++): puerta con MetaSound controlado desde C++.
// Reemplazar MIJUEGO_API por el nombre del módulo del proyecto (ej. GAMEAUDIO_API).
#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "Puerta.generated.h"

class USoundBase;
class UAudioComponent;
class UStaticMeshComponent;

UCLASS()
class MIJUEGO_API APuerta : public AActor
{
    GENERATED_BODY()

public:
    APuerta();

    /** Abre o cierra la puerta. Velocidad: 0 = lenta (chirrido largo), 1 = rápida. */
    UFUNCTION(BlueprintCallable, Category = "Puerta")
    void Alternar(float Velocidad = 0.5f);

protected:
    virtual void Tick(float DeltaTime) override;

    UPROPERTY(VisibleAnywhere)
    TObjectPtr<USceneComponent> Raiz;

    UPROPERTY(VisibleAnywhere)
    TObjectPtr<UStaticMeshComponent> Hoja;

    UPROPERTY(VisibleAnywhere)
    TObjectPtr<UAudioComponent> Audio;

    /** MetaSound con inputs: "Velocidad" (Float) y trigger "Cerrar" */
    UPROPERTY(EditAnywhere, Category = "Audio")
    TObjectPtr<USoundBase> SonidoPuerta;

    UPROPERTY(EditAnywhere, Category = "Puerta")
    float AnguloAbierta = 95.f;

private:
    bool bAbierta = false;
    float AnguloActual = 0.f;
    float AnguloObjetivo = 0.f;
    float VelocidadGrados = 90.f;
};
