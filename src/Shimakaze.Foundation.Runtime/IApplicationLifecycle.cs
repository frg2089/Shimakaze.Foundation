namespace Shimakaze.Foundation.Runtime;

public interface IApplicationLifecycle
{
    bool RequestShutdown { get; }

    /// <summary>
    /// 主循环前执行（通常用于初始化资源、预加载等）
    /// </summary>
    void OnBeforeLoop();

    /// <summary>
    /// 主循环中执行（通常用于核心业务逻辑、状态更新等）
    /// </summary>
    void OnLoop();

    /// <summary>
    /// 主循环后执行（通常用于资源清理、持久化数据、优雅停机等待等）
    /// </summary>
    void OnAfterLoop();
}
