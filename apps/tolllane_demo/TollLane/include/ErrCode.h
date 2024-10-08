
#pragma once

typedef unsigned int  OS_Error;
enum
{
    OS_NoErr = (OS_Error)0,						//操作成功
    OS_BadURLFormat = (OS_Error)-1000,			//错误的URL格式
	OS_NotEnoughSpace =(OS_Error)-999,			//内存不足
	OS_CannotOpenSocket = (OS_Error)-998,		//创建socket失败
	OS_CannotConnect = (OS_Error)-997,			//设备断开连接
	OS_InvalidArgument = (OS_Error)-996,		//无效数据
	OS_CannotSendData = (OS_Error)-995,			//发送数据失败
	OS_TRYAGAIN = (OS_Error)-994,				//服务器太忙，请再试试
	OS_OperationErr = (OS_Error)-993,			//函数调用错误
	OS_CannotOpenChn = (OS_Error)-992,			//打开通道失败
	OS_VideoNotOpen = (OS_Error)-991,			//视频通道没有打开
	OS_ConnectExist = (OS_Error)-990,			//连接已存在
	OS_PullCannotConn = (OS_Error)-989,			//pull不能连接
	OS_NotEnoughMem = (OS_Error)-988,			//内存不足
	OS_FileReadErr = (OS_Error)-987,			//文件读取出错
	OS_FileWriteErr = (OS_Error)-986,			//文件写入出错
	OS_CannotRecvData = (OS_Error)-985,			//读取数据超时
	OS_SetTimeFail = (OS_Error)-984,			//设置时间失败
	OS_DevCannotSupport = (OS_Error)-983,		//设备不支持此命令或接口
	OS_ExceedDevCapcity = (OS_Error)-982,		//超过设备存储容量
	OS_PlaySoundFail = (OS_Error)-981,			//播放声音失败
	OS_StarVoiceFail = (OS_Error)-980,			//启动对讲失败
	OS_SendVoiceFail = (OS_Error)-979,			//发送语音失败
	OS_InputAudioFail = (OS_Error)-978,			//InputAudio失败
	OS_DevNotSupportP2P = (OS_Error)-977,		//设备不支持P2P
	OS_JniError = (OS_Error)-976,               //JNI错误
	OS_JsonParseError = (OS_Error)-975,         //Json解析错误
	OS_InitThirdSDKFaild = (OS_Error)-974,		//调用第三方SDK失败
	OS_GetHandleIDFail = (OS_Error)-973,		//HandleID已经使用完
	OS_DateFormatErr = (OS_Error)-972,			//日期格式出错，日期格式不合法
	OS_InvalidDate = (OS_Error)-971,			//无效的日期（开始日期大于结束日期）
	OS_InvalidData = (OS_Error)-970,			//无效数据
	OS_VideoChannelException = -969,			//视频通道异常
};