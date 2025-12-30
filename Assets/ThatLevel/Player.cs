using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.ThatLevel
{
    public class Player : MonoBehaviour
    {
        public Rigidbody2D rb;
        public float Speed;
        public float JumpSpeed;

        private void Update()
        {
            var horizonal = Input.GetAxis("Horizontal");
            rb.linearVelocityX = horizonal * Speed;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.linearVelocityY = JumpSpeed;
            }
        }
    }
}
