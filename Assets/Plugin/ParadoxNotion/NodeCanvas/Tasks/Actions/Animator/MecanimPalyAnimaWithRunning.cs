using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
    [Category("Animation")]
    public class MecanimPalyAnimaWithRunning : ActionTask<Animator>
    {
        [RequiredField]
        public BBParameter<string> stateName;          // 动画状态名
        public BBParameter<float> crossFadeTime = 0.1f; // 过渡时间
        public BBParameter<int> layer = 0;              // 动画层
        public bool waitUntilFinish = true;             // 是否等待完成

        private int stateHash;
        private float startTime;

        protected override string info
        {
            get { return "Anim " + stateName; }
        }

        protected override void OnExecute()
        {
            stateHash = Animator.StringToHash(stateName.value);
            agent.CrossFadeInFixedTime(stateHash, crossFadeTime.value, layer.value);
            startTime = Time.time;
        }

        protected override void OnUpdate()
        {
            if (!waitUntilFinish)
            {
                EndAction(true);
                return;
            }

            // 获取当前动画状态信息
            AnimatorStateInfo stateInfo = agent.GetCurrentAnimatorStateInfo(layer.value);

            // 检查是否正在播放目标动画
            if (stateInfo.fullPathHash == stateHash)
            {
                // normalizedTime 在 0~1 之间，大于 1 表示已循环
                // 如果动画循环，normalizedTime 会持续增加
                if (stateInfo.normalizedTime < 0.99f)
                {
                    // 动画还在播放中 → 返回 Running
                    return;
                }
                else
                {
                    // 动画播放完毕 → 返回 Success
                    EndAction(true);
                    return;
                }
            }
            else
            {
                // 如果当前没有播放目标动画，可能是过渡还没开始，继续等待
                // 可以加一个超时保护，防止死循环
                if (Time.time - startTime > 5f) // 5秒超时
                {
                    EndAction(false);
                }
            }
        }
    }
}