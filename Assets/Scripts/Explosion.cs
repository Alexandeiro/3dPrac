using Invector.vCharacterController;
using StarterAssets;
using System;
using UnityEngine;

public class Explosion : MonoBehaviour
{

	[SerializeField] private float _explosionArea;
	[SerializeField] private float _explosionForce = 1000;
	[SerializeField] private GameObject _effect;
    [SerializeField] private AudioClip _explosionSound;
    private AudioSource _audioSource;

    private bool _hasExploded;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
	{
        if (_hasExploded) return;
		_hasExploded = true;
        ThirdPersonController controller = other.GetComponentInParent<ThirdPersonController>();
		controller.enabled = false;
        _effect.SetActive(true);
        if (_audioSource != null && _explosionSound != null)
        {
            _audioSource.PlayOneShot(_explosionSound);
        }

        Animator playerAnim = other.GetComponentInParent<Animator>();
		if (playerAnim != null)
			playerAnim.enabled = false;

		ExplosionForce();
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(transform.position, _explosionArea);
	}




	private void ExplosionForce()
	{
		Collider[] objects = Physics.OverlapSphere(transform.position, _explosionArea);
		for (int i = 0; i < objects.Length; i++)
		{
			Rigidbody objectRB = objects[i].GetComponent<Rigidbody>();
			if (objectRB != null)
			{
				objectRB.AddExplosionForce(_explosionForce, transform.position, _explosionArea);
			}
		}
	}



}
