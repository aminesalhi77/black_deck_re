using System;
using System.Collections.Generic;

namespace Nakama;

public delegate int Jitter(IList<Retry> retryHistory, int retryDelay, Random random);
