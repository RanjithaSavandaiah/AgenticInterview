import { HubConnectionBuilder } from '@microsoft/signalr';
import { InterviewHub, InterviewHubHandlers } from './interview-hub.service';

describe('InterviewHub', () => {
  const connection = {
    on: vi.fn(),
    onreconnected: vi.fn(),
    onclose: vi.fn(),
    start: vi.fn(async () => undefined),
    stop: vi.fn(async () => undefined),
    invoke: vi.fn(async () => undefined),
  };
  const handlers = {
    messagePosted: vi.fn(),
    statusChanged: vi.fn(),
    strikeRecorded: vi.fn(),
    codeUpdated: vi.fn(),
    summaryUpdated: vi.fn(),
    reconnected: vi.fn(),
    disconnected: vi.fn(),
  } satisfies InterviewHubHandlers;

  let hub: InterviewHub;

  beforeEach(() => {
    vi.clearAllMocks();
    vi.spyOn(HubConnectionBuilder.prototype, 'build').mockReturnValue(connection as never);
    hub = new InterviewHub();
  });

  afterEach(() => vi.restoreAllMocks());

  it('subscribes to everything the server sends before it connects', async () => {
    connection.start.mockImplementationOnce(async () => {
      expect(connection.on.mock.calls).toEqual([
        ['MessagePosted', handlers.messagePosted],
        ['StatusChanged', handlers.statusChanged],
        ['StrikeRecorded', handlers.strikeRecorded],
        ['CodeUpdated', handlers.codeUpdated],
        ['SummaryUpdated', handlers.summaryUpdated],
      ]);
    });

    await hub.connect(handlers);

    expect(connection.onreconnected).toHaveBeenCalledWith(handlers.reconnected);
    expect(connection.onclose).toHaveBeenCalledWith(handlers.disconnected);
    expect(connection.start).toHaveBeenCalled();
  });

  it('calls the hub methods with their arguments', async () => {
    await hub.connect(handlers);

    await hub.join('1');
    await hub.observe('1');
    await hub.answer('1', { id: 'a', text: 'text', spokenSeconds: 3 });
    await hub.submitCode('1', 'b', 'code');
    await hub.askForHelp('1', 'c', 'Hint');
    await hub.reportViolation('1', 'Paste');
    await hub.finish('1');

    expect(connection.invoke.mock.calls).toEqual([
      ['Join', '1'],
      ['Observe', '1'],
      ['Answer', '1', { id: 'a', text: 'text', spokenSeconds: 3 }],
      ['SubmitCode', '1', 'b', 'code'],
      ['AskForHelp', '1', 'c', 'Hint'],
      ['ReportViolation', '1', 'Paste'],
      ['Finish', '1'],
    ]);
  });

  it('closes the previous connection', async () => {
    await hub.connect(handlers);
    await hub.connect(handlers);
    expect(connection.stop).toHaveBeenCalledTimes(1);

    await hub.disconnect();
    expect(connection.stop).toHaveBeenCalledTimes(2);
  });

  it('rejects calls without a connection', async () => {
    await expect(hub.finish('1')).rejects.toThrow('no connection');
  });
});
