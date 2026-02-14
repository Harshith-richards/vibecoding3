import * as signalR from '@microsoft/signalr';

export const notificationConnection = new signalR.HubConnectionBuilder()
  .withUrl('/hubs/notifications')
  .withAutomaticReconnect()
  .build();
