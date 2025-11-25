using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashVisual : MonoBehaviour
{
    public ParticleSystem slashParticles;

    public void PlaySlashEffect(Vector3 direction)
    {
        slashParticles.transform.rotation = Quaternion.LookRotation(direction);
        slashParticles.Play();
    }
}
