import { Service } from '@angular/core';
import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { HelpRequest, InterviewStatus, TranscriptEntry, ViolationType } from './interview.models';

export interface InterviewHubHandlers {
  messagePosted(message: TranscriptEntry): void;
  statusChanged(status: InterviewStatus, reason: string | null): void;
  strikeRecorded(strikeCount: number, strikeLimit: number): void;
  codeUpdated(code: string): void;
  summaryUpdated(summary: string): void;
  /** The server forgets a connection's subscriptions, so they have to be renewed. */
  reconnected(): void;
  disconnected(): void;
}

/** Typed access to the SignalR hub. */
@Service()
export class InterviewHub {
  private connection: HubConnection | null = null;

  async connect(handlers: InterviewHubHandlers): Promise<void> {
    await this.disconnect();

    const connection = new HubConnectionBuilder()
      .withUrl('/hubs/interview')
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();
    connection.on('MessagePosted', handlers.messagePosted);
    connection.on('StatusChanged', handlers.statusChanged);
    connection.on('StrikeRecorded', handlers.strikeRecorded);
    connection.on('CodeUpdated', handlers.codeUpdated);
    connection.on('SummaryUpdated', handlers.summaryUpdated);
    connection.onreconnected(handlers.reconnected);
    connection.onclose(handlers.disconnected);

    this.connection = connection;
    await connection.start();
  }

  async disconnect(): Promise<void> {
    const connection = this.connection;
    this.connection = null;
    await connection?.stop();
  }

  join(sessionId: string): Promise<void> {
    return this.invoke('Join', sessionId);
  }

  observe(sessionId: string): Promise<void> {
    return this.invoke('Observe', sessionId);
  }

  /** The server ignores a reply whose `id` it has seen before, so it is safe to send one again. */
  answer(sessionId: string, answer: { id: string; text: string; spokenSeconds: number | null }): Promise<void> {
    return this.invoke('Answer', sessionId, answer);
  }

  submitCode(sessionId: string, replyId: string, code: string): Promise<void> {
    return this.invoke('SubmitCode', sessionId, replyId, code);
  }

  askForHelp(sessionId: string, replyId: string, request: HelpRequest): Promise<void> {
    return this.invoke('AskForHelp', sessionId, replyId, request);
  }

  reportViolation(sessionId: string, type: ViolationType): Promise<void> {
    return this.invoke('ReportViolation', sessionId, type);
  }

  finish(sessionId: string): Promise<void> {
    return this.invoke('Finish', sessionId);
  }

  private invoke(method: string, ...args: unknown[]): Promise<void> {
    return this.connection
      ? this.connection.invoke(method, ...args)
      : Promise.reject(new Error('There is no connection to the interview.'));
  }
}
