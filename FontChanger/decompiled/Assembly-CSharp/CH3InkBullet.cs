using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x020000A7 RID: 167
public class CH3InkBullet : TMGMonoBehaviour
{
	// Token: 0x060007A6 RID: 1958 RVA: 0x0003188C File Offset: 0x0002FA8C
	public void OnParticleCollision(GameObject other)
	{
		int safeCollisionEventSize = this.m_Particles.GetSafeCollisionEventSize();
		this.m_ParticleCollisionEvents = null;
		this.m_ParticleCollisionEvents = new List<ParticleCollisionEvent>(safeCollisionEventSize);
		int collisionEvents = this.m_Particles.GetCollisionEvents(other, this.m_ParticleCollisionEvents);
		for (int i = 0; i < collisionEvents; i++)
		{
			ParticleCollisionEvent particleCollisionEvent = this.m_ParticleCollisionEvents[i];
			IHittable component = other.GetComponent<IHittable>();
			if (component != null)
			{
				RaycastHit raycastHit = default(RaycastHit);
				raycastHit.point = particleCollisionEvent.intersection;
				raycastHit.normal = particleCollisionEvent.normal;
				WeaponInfo weaponInfo = new WeaponInfo();
				weaponInfo.Damage = 2;
				weaponInfo.ImpactType = ImpactType.BLUNT;
				weaponInfo.IsBullet = true;
				weaponInfo.Attacker = GameManager.Instance.Player.gameObject;
				weaponInfo.Audio = new List<AudioClip>();
				weaponInfo.Audio.Add(GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/SFX/Gun/SFX_Ink_Gun_Impact"));
				component.Hit(raycastHit, weaponInfo);
			}
		}
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x00031989 File Offset: 0x0002FB89
	protected override void OnDisposed()
	{
		this.m_ParticleCollisionEvents = null;
		base.OnDisposed();
	}

	// Token: 0x040006DB RID: 1755
	[SerializeField]
	private ParticleSystem m_Particles;

	// Token: 0x040006DC RID: 1756
	private List<ParticleCollisionEvent> m_ParticleCollisionEvents;
}
