import cors from "@koa/cors";
import { Socket, Server } from "socket.io";

const options = {
  origin: "*", // Replace with your frontend application's origin
  methods: ["GET", "POST", "PUT", "DELETE", "OPTIONS"],
  allowedHeaders: ["Content-Type", "Authorization"],
  credentials: true,
};

export const initSocketIO = (server: any): Server => {
  // io = require("socket.io")(server, {
  //     cors: {
  //         cors: {
  //             origin: '*', // Allow requests from any origin (for local testing)
  //             methods: ['GET', 'POST', 'PUT', 'DELETE', 'OPTIONS'],
  //             allowedHeaders: ['Content-Type', 'Authorization'],
  //           },
  //     }
  // });

  const io = new Server(server, {
    cors: {
      origin: "*", // Allow requests from any origin (for local testing)
      methods: ["GET", "POST", "PUT", "DELETE", "OPTIONS"],
      allowedHeaders: ["Content-Type", "Authorization"],
    },
  });

  console.log("Socket io");
  io.on("connection", (socket: Socket) => {
    console.log("A user connected");

    // Handle Socket.IO events here
    socket.on("connect", () => {
      console.log("User connect");
    });

    // Handle Socket.IO events here
    socket.on("disconnect", () => {
      console.log("User disconnected");
    });

    // // Handle Socket.IO events here
    // socket.on("inplay_action", () => {
    //   console.log("This is inplay_action");
    // });

    // // Handle Socket.IO events here
    // socket.on("player_join", () => {
    //   console.log("This is inplay_action");
    // });
  });

  return io;
};

export const registerShowGameAction = (io: Server, show_game_action: any) => {
  io.engine.on("show_game_action", (payload) => {
    console.log("This is show_game_action");
    payload;
  });
};

// export const getIOInstance = ()=>{
//     if(!io){
//         throw new Error('Socket.IO has not been initialized.');
//     }
//     return io;
// }

// export const broadcast = (event: string, data: any) => {
//     io.emit(event,data);
// }
