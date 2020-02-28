# Character Module Design

这里要使用事件驱动来完成对玩家控制的响应

## 架构设计

Unity及对其的操作，这是第一层

引用第一层进行更高层级的操作，此为第二层

那么，对于这些Ability，我应该更加仔细的思考他们

首先

- 每一个Ability应该是IAction的集合体

- 包含一个或多个Condition构成的Event

-

做了一下前向删除操作

Opsive的实现方式

State=>StateBehavior/StateObject=>Ability/xxState
