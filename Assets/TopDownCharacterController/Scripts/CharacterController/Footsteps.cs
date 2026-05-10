using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Footsteps : MonoBehaviour
{
    [SerializeField] private AudioClip[] _leftFootstepSounds;
    [SerializeField] private AudioClip[] _rightFootstepSounds;

    [SerializeField] private float _stepDistance = 2.0f;
    [SerializeField] private Vector2 _stepVariationRange = new Vector2(0f, 0.5f);

    private AudioSource _audioSource;

    private Vector3 _lastPosition;

    private bool _leftStep = true;

    private float _distanceMoved;
    private float _stepVariation;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _lastPosition = transform.position;
    }

    private void FixedUpdate()
    {
        _distanceMoved += (transform.position - _lastPosition).magnitude;

        if (_distanceMoved >= _stepDistance + _stepVariation)
        {
            PlayFootstep();
            _distanceMoved = 0f;
            _stepVariation = Random.Range(_stepVariationRange.x, _stepVariationRange.y);
        }

        _lastPosition = transform.position;
    }

    private void PlayFootstep()
    {
        AudioClip[] stepSounds = _leftStep ? _leftFootstepSounds : _rightFootstepSounds;
        if (stepSounds == null || stepSounds.Length == 0)
        {
            stepSounds = _leftStep ? _rightFootstepSounds : _leftFootstepSounds;
        }

        if (stepSounds == null || stepSounds.Length == 0)
            return;

        AudioClip stepSound = stepSounds[Random.Range(0, stepSounds.Length)];
        if (stepSound != null)
            _audioSource.PlayOneShot(stepSound);

        _leftStep = !_leftStep;
    }
}
