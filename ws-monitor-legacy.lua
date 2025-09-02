local completion = require('cc.completion')
local expect = require('cc.expect')
local pretty = require('cc.pretty')
local strings = require('cc.strings')

--[[
    Base64 enc / dec
    By Alex Kloss <alexthkloss@web.de>
    LGPL2
    http://lua-users.org/wiki/BaseSixtyFour
]]--
do  local a='ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/'
    function enc(b)return(b:gsub('.',function(c)local d,a='',c:byte()for e=8,1,-1 do d=d..(a%2^e-a%2^(e-1)>0 and'1'or'0')end;return d end)..'0000'):gsub('%d%d%d?%d?%d?%d?',function(c)if#c<6 then return''end;local f=0;for e=1,6 do f=f+(c:sub(e,e)=='1'and 2^(6-e)or 0)end;return a:sub(f+1,f+1)end)..({'','==','='})[#b%3+1]end
    function dec(b)b=string.gsub(b,'[^'..a..'=]','')return b:gsub('.',function(c)if c=='='then return''end;local d,g='',a:find(c)-1;for e=6,1,-1 do d=d..(g%2^e-g%2^(e-1)>0 and'1'or'0')end;return d end):gsub('%d%d%d?%d?%d?%d?%d?%d?',function(c)if#c~=8 then return''end;local f=0;for e=1,8 do f=f+(c:sub(e,e)=='1'and 2^(8-e)or 0)end;return string.char(f)end)end
end

-- https://gist.github.com/jrus/3197011
do local a=math.random;function uuid()local b='xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'return string.gsub(b,'[xy]',function(c)local d=c=='x'and a(0,0xf)or a(8,0xb)return string.format('%x',d)end)end end

--[[
    Crc32
    By David Manura
    MIT
    http://lua-users.org/wiki/BaseSixtyFour
]]--
do local type=type;local require=require;local setmetatable=setmetatable;local a=require('bit32')local b=a.bxor;local c=a.bnot;local d=a.band;local e=a.rshift;local f=0xEDB88320;local function g(h)local i={}local j=setmetatable({},i)function i:__index(k)local l=h(k)j[k]=l;return l end;return j end;local m=g(function(n)local o=n;for p=1,8 do local q=d(o,1)o=e(o,1)if q==1 then o=b(o,f)end end;return o end)local function r(s,o)o=c(o or 0)local t=e(o,8)local u=m[b(o%256,s)]return c(b(t,u))end;local function v(w,o)o=o or 0;for n=1,#w do o=r(w:byte(n),o)end;return o end;function crc32(w,o)if type(w)=='string'then return v(w,o)else return r(w,o)end end end

local TERM = term.current()
local TERM_W, TERM_H = TERM.getSize()

local HEADER = window.create(TERM, 1, 1, TERM_W, 2)
local TIP = window.create(HEADER, 1, 2, TERM_W, 1)
local LOG = window.create(TERM, 1, 3, TERM_W, TERM_H - 3)
local FOOTER = window.create(TERM, 1, TERM_H, TERM_W, 1)

term.clear()

HEADER.setCursorBlink(false)
HEADER.setBackgroundColour(colors.lightGray)
HEADER.setTextColour(colors.black)
HEADER.clear()

local version = '1.2'
local title = 'WebSocket Monitor v'..version
HEADER.setCursorPos(math.floor(TERM_W / 2 - #title / 2 + 0.5), 1)
HEADER.write(title)

TIP.setCursorBlink(false)
TIP.setBackgroundColour(colors.black)
TIP.setTextColour(colors.gray)
TIP.clear()

LOG.setCursorBlink(false)
LOG.setBackgroundColour(colors.black)
LOG.setTextColour(colors.white)
LOG.clear()

FOOTER.setCursorBlink(true)
FOOTER.setBackgroundColour(colors.lightGray)
FOOTER.setTextColour(colors.black)
FOOTER.clear()

local _log_name_colors = { debug = 'a', info = '3', usage = '4', warning = '1', error = 'e', ['>'] = '7' }
local function log(name, ...)
    local w, h = LOG.getSize()
    local concat = table.concat({ ... })
    local final
    if name then
        if name == '>' then
            final = '> ' .. concat
        else
            final = name .. ': ' .. concat
        end
    else
        final = concat
    end
    
    local wrapped = strings.wrap(final, w)
    for i, v in ipairs(wrapped) do
        LOG.scroll(1)
        LOG.setCursorPos(1, h)

        local color = _log_name_colors[name]
        if not color then
            color = '3'
        end
        
        if i == 1 and name then
            LOG.blit(v, color:rep(#name) .. ('0'):rep(#v - #name), ('f'):rep(#v))
        else
            LOG.write(v)
        end
    end
end

local tipIndex = 1
local tipDelay = 20
local tipTimer = nil

local tips = {
--  "XXXXXXXXXXXXXXXXXXXXXXXXXX"
    "Try the 'help' command",
    'Try up or down arrow!',
    'Subscribe & skip passwords',
    'WebSockets, and how!'
}
local function updateTip()
    local tip = tips[tipIndex]
    tipIndex = tipIndex + 1
    if tipIndex > #tips then
        tipIndex = 1
    end

    if TIP.isVisible() then
        TIP.setCursorBlink(false)
        TIP.setCursorPos(math.floor((TERM_W / 2) - (#tip / 2) + 0.5) + 1, 1)
        TIP.clearLine()
        --HEADER.setBackgroundColour(colors.lightGray)
        --HEADER.setTextColour(colors.gray)
        TIP.write(tip)
    end

    tipTimer = os.startTimer(tipDelay)
end
updateTip()

-- ----------------------------------------------------------------------------------------------------

local CLIENT = nil
local CLIENT_URL = nil
local CLIENT_REQUESTS = {}
local CLIENT_TIMEOUTS = {}

function _runRequestCallback(requestId, message)
    local metadata = CLIENT_REQUESTS[requestId]
    if not metadata then return nil end
    os.cancelTimer(metadata.timer)
    CLIENT_REQUESTS[requestId] = nil
    return pcall(metadata.callback, message)
end

function handleResponse(message)
    if not message.requestId then return end
    local result, err = _runRequestCallback(message.requestId, message)
    if result == false then
        log('error', 'failed to handle response: ', err)
    end
end

function handleTimeout(requestId)
    local result = _runRequestCallback(requestId)
    if result == false then
        log('error', 'failed to handle timeout: ', requestId)
    end
end

function sendRequest(data, callback, timeout)
    local requestId = uuid()
    if callback then
        local timer = os.startTimer(timeout)
        CLIENT_REQUESTS[requestId] = {
            callback = callback,
            timer = timer,
        }
        CLIENT_TIMEOUTS[timer] = requestId
    end
    data.requestId = requestId
    CLIENT.send(textutils.serialiseJSON(data))
end

function nestedpairs(tbl)
    local stack = { { tbl = tbl, lastKey = nil } }
    return function()
        local ret = nil
        while ret == nil and #stack > 0 do
            local top = stack[#stack]
            local key, value = next(top.tbl, top.lastKey)
            top.lastKey = key

            if value then
                if type(value) == 'table' then
                    table.insert(stack, { tbl = value, lastKey = nil })
                else
                    ret = { key, value, #stack }
                end
            end

            if key == nil then
                table.remove(stack)
            end
        end
        return ret
    end
end

function sortedpairs(tbl)
    local keys = {}
    for k, _ in pairs(tbl) do table.insert(keys, k) end
    table.sort(keys)

  local i, k
  return function()
    i, k = next(keys, i)
    return k, tbl[k]
  end
end

function connect(url)
    if CLIENT_URL then
        log('error', 'already connecting')
        return
    elseif CLIENT then
        log('error', 'already connected')
        return
    end

    --[[local schema = hostname:match('^([^:]+)://')
    if schema and #schema > 0 then
        hostname = hostname:sub(#schema + 4)
    end]]

    local uniqueId = uuid()
    if url:find('?', 1, true) then
        url = url .. '&_='..uniqueId
    else
        url = url .. '?_='..uniqueId
    end
    CLIENT_URL = url
    
    http.websocketAsync(url, {
        ['ngrok-skip-browser-warning'] = '1',
    })
end

local function runHandler(handlers, name, ...)
    local handler = handlers[name]
    if not handler then return nil, 'unknown handler' end
    return pcall(handler, ...)
end

local SUBSCRIPTIONS = {
--[[
    ['instance'] = {
        subscribed = boolean,
        syncAll = boolean,
        syncFiles = {
            ['path'] = boolean,
        },
    },
]]--
}

local LOCKS = {
--[[
    ['path'] = {
        owner = string,
        cancel = function or nil,
    },
]]--
}

local PROCESS = nil
--[[ {
    coroutine = thread,
    window = window,
    active_terminal = window,
    event_filter = string or nil,
} ]]--

local function resumeProcess(eventName, ...)
    if not PROCESS then return end
    local event_filter = PROCESS.event_filter
    if event_filter == nil or event_filter == eventName or eventName == 'terminate' then
        term.redirect(PROCESS.active_terminal)

        local ok, result = coroutine.resume(PROCESS.coroutine, eventName, ...)
        PROCESS.active_terminal = term.current()

        if ok then
            PROCESS.event_filter = result
        else
            printError(result)
        end
    end
    if coroutine.status(PROCESS.coroutine) == 'dead' then
        return true
    end
    return false
end

local function canLock(path)
    local existing = LOCKS[path]
    if existing then
        return false, existing
    end
    return true
end

local function lock(path, owner, cancelFunc)
    path = path:lower()

    local canlock, existing = canLock(path)
    if not canlock then
        return false, existing
    end

    local lock = {
        owner = owner or 'unknown',
        cancel = type(cancelFunc) == 'function' and cancelFunc or nil,
    }
    LOCKS[path] = lock

    return true, lock
end

local function releaseLock(path)
    LOCKS[path:lower()] = nil
end

local function calculateCrc32(path)
    if not fs.exists(path) then return nil, 'notfound' end

    local locked, existing = lock(path, 'crc32')
    if not locked then
        return false, 'locked'
    end

    local file, err = fs.open(path, 'rb')
    if err then
        releaseLock(path)
        return false, err
    end

    local hash = crc32(file.readAll())
    file.close()
    
    releaseLock(path)

    return hash
end

local COMMAND_HANDLERS

local function syncCheck(instance, path, crc)
    local canlock, existing = canLock(path)
    if not canlock then
        log('error', 'could not sync ', instance, ':', path, ' because it is busy! (reason: locked)')
        return
    end

    local localCrc, err = calculateCrc32(path)
    if localCrc == false then
        log('error', 'could not sync ', instance, ':', path, ' because it is busy! (reason: ', err, ')')
        return
    end

    if crc ~= localCrc then
        COMMAND_HANDLERS.fetch(instance, path, 0, 0, nil, function(_, _, success)
            if not success then
                log('error', 'failed to sync ', instance, ':', path, '!')
                return
            end
        end)
    end
end

local MSG_HANDLERS = {
    ping = function(message)
        CLIENT.send(textutils.serialiseJSON({
            type = 'pong'
        }))
    end,
    subscribe = function(message)
        log('info', 'subscribed (', message.instance, ')')
        local subscription = SUBSCRIPTIONS[message.instance] or {
            subscribed = false,
            syncAll = false,
            syncFiles = {},
        }
        subscription.subscribed = true
        SUBSCRIPTIONS[message.instance] = subscription
    end,
    unsubscribe = function(message)
        log('info', 'unsubscribed (', message.instance, ', deleted: ', tostring(message.deleted), ')')
        local subscription = SUBSCRIPTIONS[message.instance]
        if subscription then
            subscription.subscribed = false
        end
    end,
    file_modified = function(message)
        log('info', 'modified ', message.instance, ':', message.path, ' (' .. message.operation .. ')')
        local subscription = SUBSCRIPTIONS[message.instance]
        if subscription and subscription.subscribed and (subscription.syncAll or subscription.syncFiles[message.path:lower()]) then
            syncCheck(message.instance, message.path, message.crc)
        end
    end,
    directory_modified = function(message)
        log('info', 'modified ', message.instance, ':', message.path, ' (' .. message.operation .. ')')
    end,
}

local EVENT_HANDLERS = {
    term_resize = function()
        local TERM_W, TERM_H = TERM.getSize()
        HEADER.reposition(1, 1, TERM_W, 2)
        TIP.reposition(1, 2, TERM_W, 1)
        LOG.reposition(1, 3, TERM_W, TERM_H - 3)
        FOOTER.reposition(1, TERM_H, TERM_W, 1)
    end,
    websocket_message = function(url, contents)
        if url ~= CLIENT_URL then return end

        -- Try to parse message contents as JSON
        local message, err = textutils.unserialiseJSON(contents)
        if err or type(message.type) ~= 'string' or #message.type == 0 then
            log('error', 'invalid message')
            return
        end

        -- Call handler if it exists
        local success, exitOrErr = runHandler(MSG_HANDLERS, message.type, message)
        if success == false then
            log('error', "failed to handle '" .. message.type .. "' message:", exitOrErr)
        else
            -- Call callback if it exists
            handleResponse(message)

            if success == true then
                return exitOrErr
            end

            return
        end

        -- Call callback if it exists even without a message handler
        handleResponse(message)
    end,
    timer = function(timer)
        if timer == tipTimer then
            updateTip()
            return
        end

        -- Check for websocket request timeouts
        local requestId = CLIENT_TIMEOUTS[timer]
        if requestId then handleTimeout(requestId) end
    end,
    websocket_success = function(url, client)
        if url ~= CLIENT_URL then return end
        CLIENT = client
        CLIENT_URL = url
        log('info', 'connected')
    end,
    websocket_failure = function(url, err)
        if url ~= CLIENT_URL then return end
        CLIENT = nil
        CLIENT_URL = nil
        log('error', 'failed to connect: ', err)
    end,
    websocket_closed = function(url, reason, code)
        if url ~= CLIENT_URL then return end
        CLIENT = nil
        CLIENT_URL = nil
        for instance, subscription in pairs(SUBSCRIPTIONS) do
            subscription.subscribed = false
        end
        log('info', 'socket closed')
    end,
    terminate = function()
        if CLIENT then CLIENT.close() end
        return true
    end,
}

COMMAND_HANDLERS = {
    help = nil,
    connect = function(hostname)
        if not hostname or #hostname == 0 then
            log('usage', 'connect <hostname>')
            return
        end
        connect(hostname)
    end,
    disconnect = function()
        if not CLIENT then
            log('error', 'no connection')
            return
        end
        CLIENT.close()
    end,
    subscribe = function(instance, password, callback)
        if not instance or #instance == 0 then
            log('usage', 'subscribe <instance> [password]')
            return
        end

        if not CLIENT then
            log('error', 'no connection')
            return
        end

        sendRequest({
            type = 'subscribe',
            instance = instance,
            password = password,
        }, function(message)
            local success = true

            if not message then
                log('error', 'subscribe timeout')
                success = false
            end

            if message.type == 'error' then
                log('error', message.message)
                success = false
            end

            if callback then
                callback(instance, success)
            end
        end, 3)
    end,
    unsubscribe = function(instance)
        if not instance or #instance == 0 then
            log('usage', 'unsubscribe <instance> ')
            return
        end

        if not CLIENT then
            log('error', 'no connection')
            return
        end

        sendRequest({
            type = 'unsubscribe',
            instance = instance,
        }, function(message)
            if not message then
                log('error', 'unsubscribe timeout')
            end

            if message.type == 'error' then
                log('error', message.message)
            end
        end, 3)
    end,
    list = function()
        if not CLIENT then
            log('error', 'no connection')
            return
        end

        sendRequest({
            type = 'manifest',
            operation = 'list',
        }, function(message)
            if not message then
                log('error', 'list timeout')
            elseif message.type == 'error' then
                log('error', message.message)
            else
                log('info', 'available instances:', v)
                for _, v in ipairs(message.data) do
                    log(nil, '  ', v)
                end
            end
        end, 3)
    end,
    info = function(instance, path, password, callback)
        if not instance or #instance == 0 or not path or #path == 0 then
            log('usage', 'info <instance> <path> [password]')
            return
        end

        if not CLIENT then
            log('error', 'no connection')
            return
        end

        local requestType = (path:sub(-1) == '/' or path:sub(-1) == '\\') and 'directory' or 'file'
        sendRequest({
            type = requestType,
            instance = instance,
            password = password,
            operation = 'info',
            path = path,
        }, function(message)
            if not message then
                log('error', 'info timeout')
                callback(instance, path, nil)
            elseif message.type == 'error' then
                log('error', message.message)
                callback(instance, path, nil)
            else
                if not callback then
                    log('info', requestType, ' info of ', path, ':')
                    for k, v in sortedpairs(message.data) do
                        log(nil, '  ', k, ' = ', tostring(v))
                    end
                else
                    callback(instance, path, message.data)
                end
            end
        end, 3)
    end,
    contents = function(instance, password)
        if not instance or #instance == 0 then
            log('usage', 'contents <instance> [password]')
            return
        end

        if not CLIENT then
            log('error', 'no connection')
            return
        end

        sendRequest({
            type = 'manifest',
            instance = instance,
            password = password,
            operation = 'contents',
        }, function(message)
            if not message then
                log('error', 'list timeout')
            elseif message.type == 'error' then
                log('error', message.message)
            else
                log('info', 'files structure of ', instance, ':')

                local paths = {}

                for v in nestedpairs(message.data) do
                    local filename, filepath, depth = unpack(v)
                    log(nil, ('  '):rep(depth), filename)
                end

                return paths
            end
        end, 3)
    end,
    fetch = function(instance, path, fetchOffset, fetchLength, password, callback)
        if not instance or #instance == 0 or not path or #path == 0 then
            log('usage', 'fetch <instance> <path> [offset] [length] [password]')
            if callback then callback(instance, path, false) end
            return
        end

        fetchOffset = fetchOffset and tonumber(fetchOffset) or 0
        fetchLength = fetchLength and tonumber(fetchLength) or 0

        if not CLIENT then
            log('error', 'no connection')
            if callback then callback(instance, path, false) end
            return
        end

        local locked, existing = lock(path, 'fetch')
        if not locked then
            log('error', instance, ':', path, ' is busy!')
            if callback then callback(instance, path, false) end
            return
        end

        local file = nil

        local function close(success)
            if file then
                file.close()
            end
            releaseLock(path)
            if callback then callback(instance, path, success) end
        end

        function handleFileResponse(message)
            if not message then
                log('error', 'fetch timeout')
                close(false)
            elseif message.type == 'error' then
                log('error', message.message)
                close(false)
            else
                -- First response init
                if not file then
                    fetchOffset = message.data.offset
                    if fetchLength == 0 then
                        fetchLength = message.data.totalLength - fetchOffset
                    end
                    if fetchOffset + fetchLength > message.data.totalLength then
                        fetchLength = message.data.totalLength - fetchOffset
                    end

                    if fs.getFreeSpace(path) < fetchLength then
                        log('error', 'not enough space! (total: ', tostring(fetchLength), ')')
                        close(false)
                        return
                    end

                    file = fs.open(path, 'wb')
                end

                -- Still not open?
                if not file then
                    log('error', 'failed to open: ', path)
                    close(false)
                    return
                end

                -- Decode
                local data = dec(message.data.chunk)
                if #data ~= message.data.chunkLength then
                    log('error', 'chunk actual length differs from specified chunk length!')
                    close(false)
                    return
                end

                local success, err = pcall(file.write, data)
                if not success then
                    log('error', 'write failure: ', err:sub(8))
                    close(false)
                    return
                end

                if (message.data.offset + message.data.chunkLength) - fetchOffset < fetchLength then
                    local nextOffset = message.data.offset + message.data.chunkLength
                    
                    -- log('info', '  fetching... (', tostring(nextOffset - fetchOffset), '/', tostring(fetchLength), ')');
                    LOG.write('.') -- TODO: Wrap

                    sendRequest({
                        type = 'file',
                        instance = instance,
                        password = password,
                        operation = 'fetch',
                        path = path,
                        data = {
                            encoding = 'base64',
                            offset = nextOffset,
                            chunkLength = fetchLength
                        },
                    }, handleFileResponse, 30)
                else
                    log('info', '  complete (total: ', tostring(fetchLength), ')')
                    close(true)
                end
            end
        end

        sendRequest({
            type = 'file',
            instance = instance,
            password = password,
            operation = 'fetch',
            path = path,
            data = {
                encoding = 'base64',
                offset = fetchOffset,
                chunkLength = math.min(4096, fetchLength),
            },
        }, handleFileResponse, 3)

        log('info', 'fetching...');
    end,
    ['fetch-all'] = function(instance, password)
        if not instance or #instance == 0 then
            log('usage', 'fetch-all <instance> [password]')
            return
        end

        if not CLIENT then
            log('error', 'no connection')
            return
        end

        sendRequest({
            type = 'manifest',
            instance = instance,
            password = password,
            operation = 'contents',
        }, function(message)
            if not message then
                log('error', 'list timeout')
            elseif message.type == 'error' then
                log('error', message.message)
            else
                local iter = nestedpairs(message.data)
                local function fetchnext(lastInstance, lastPath, success)
                    if not success then
                        log('error', 'aborting - failed to fetch ', lastInstance, ':', lastPath)
                        return
                    end

                    local v = iter()
                    if not v then
                        log(nil, 'done!')
                        return
                    end

                    local filename, filepath, depth = unpack(v)
                    log(nil, 'fetching ', filepath, '...')

                    COMMAND_HANDLERS.fetch(instance, filepath, 0, 0, password, fetchnext)
                end
                fetchnext(nil, nil, true)
            end
        end, 3)
    end,
    ['sync'] = function(instance, path, password)
        if not instance or #instance == 0 or not path or #path == 0 then
            log('usage', 'sync <instance> <path> [password]')
            return
        end

        if not CLIENT then
            log('error', 'no connection')
            return
        end

        local function setupSync(subscriptionInstance, success)
            if not success then
                log('error', 'aborting - failed to subscribe to ', lastInstance)
                return
            end
            
            local subscription = SUBSCRIPTIONS[instance]
            if not subscription or not subscription.subscribed then
                log('error', 'failure - still not subscribed')
                return
            end

            COMMAND_HANDLERS.info(instance, path, password, function(_, _, info)
                if not info then
                    log('error', 'failure - unknown file')
                    return
                end
                
                subscription.syncFiles[path:lower()] = info.crc
                log('info', 'syncing ', instance, ':', path, ' (crc: ', string.format('%x', info.crc), ')')

                syncCheck(instance, path, info.crc)
            end)
        end

        -- Subscribe if needed
        local subscription = SUBSCRIPTIONS[instance]
        if not subscription or not subscription.subscribed then
            COMMAND_HANDLERS.subscribe(instance, password, setupSync)
        else
            setupSync(instance, true)
        end
    end,
    shell = function(program, ...)
        if not multishell then
            log('error', 'Not a multishell environment')
            return
        end

        local id
        if program then
            id = shell.openTab(program, ...)
        else
            id = shell.openTab('/rom/programs/shell.lua')
        end
        shell.switchTab(id)
    end,
    --[[run = function(path, ...)
        if PROCESS then log('error', 'running multiple processes is unsupported at this time') end

        -- Hide tip, log, and footer windows
        TIP.setVisible(false)
        LOG.setVisible(false)
        FOOTER.setVisible(false)

        -- Setup process
        local window = window.create(TERM, 1, 2, TERM_W, TERM_H - 1)
        window.clear()

        local active_terminal = {}
        for k in pairs(term.native()) do active_terminal[k] = tProcess.window[k] end

        local args = { ... }
        PROCESS = {
            coroutine = function()
                os.run({ shell, multishell }, path, args)
            end,
            window = window,
            active_terminal = active_terminal,
            event_filter = nil,
        }

        -- Start process
        resumeProcess()
    end,]]--
    exit = function()
        os.queueEvent('terminate')
    end,
}

COMMAND_HANDLER_NAMES = {}
for k, v in pairs(COMMAND_HANDLERS) do table.insert(COMMAND_HANDLER_NAMES, k) end

table.sort(COMMAND_HANDLER_NAMES)
table.insert(COMMAND_HANDLER_NAMES, 1, 'help')

function COMMAND_HANDLERS.help()
    log('commands', '<name> <req> [opt] ...')
    for _, name in ipairs(COMMAND_HANDLER_NAMES) do
        log(nil, '  ' .. name)
    end
end

-- Start event loop
local run = true
local history = {}
local file = fs.open('/.wsm-history', 'r')
if file then
    while true do
        local line = file.readLine()
        if not line then break end
        table.insert(history, line)
    end
    file.close()
end

local function saveHistory()
    local file = fs.open('/.wsm-history', 'w')
    if file then
        for _, v in ipairs(history) do
            file.writeLine(v)
        end
        file.close()
    end
end

local function beginRead(window, ...)
    local tbl = setmetatable({
        window = window,
        args = { ... },
        coroutine = nil,
        filter = nil,
        result = nil,
    }, {
        __call = function(self, eventName, ...)
            if not self.window.isVisible() then return false, nil end

            -- Redirect term
            local old = term.redirect(self.window)
            window.restoreCursor()

            -- Resume read
            local dead = false
            if self.filter == nil or self.filter == eventName or eventName =='terminate' then
                local success, result = coroutine.resume(self.coroutine, eventName, ...)
                if not success then
                    return false, result
                else
                    self.filter = result
                end
                dead = coroutine.status(self.coroutine) == 'dead'
            end

            -- Restore term
            term.redirect(old)
            if old.restoreCursor then
                old.restoreCursor()
            end

            -- Return result if coroutine dead
            if dead then
                return true, self.result
            end
        end,
    })
    tbl.coroutine = coroutine.create(function()
        tbl.result = read(unpack(tbl.args))
    end)
    return tbl
end

local inputRead = nil
while run do
    local eventData = { os.pullEventRaw() }

    -- Run app events
    local success, exitOrErr = runHandler(EVENT_HANDLERS, unpack(eventData))
    if success == true and exitOrErr then
        log('info', 'good bye')
        run = false
    elseif success == false then
        log('error', "failed to handle '" .. eventName .. "' event:", exitOrErr)
        run = false
    end

    -- Setup input if needed
    if not inputRead or inputRead.result then
        -- Setup input window again
        FOOTER.setCursorPos(1, 1)
        FOOTER.blit('>', '7', '8')
        FOOTER.setCursorPos(3, 1)
        FOOTER.setBackgroundColour(colors.lightGray)
        FOOTER.setTextColour(colors.black)

        -- Start reading
        inputRead = beginRead(
            FOOTER,
            nil,
            history,
            function(partial)
                if #partial == 0 then return end
                return completion.choice(partial, COMMAND_HANDLER_NAMES, true)
            end,
            ''
        )
    end

    local success, inputOrErr = inputRead(unpack(eventData))
    if success and inputOrErr and #inputOrErr > 0 then
        local input = inputOrErr

        if #history == 0 or history[#history] ~= input then
            table.insert(history, input)
        end

        log('>', input)

        local arg = {}
        for str in string.gmatch(input, '([^ ]+)') do
            table.insert(arg, str)
        end
        
        local success, exitOrErr = runHandler(COMMAND_HANDLERS, arg[1], unpack(arg, 2))
        if success == nil then
            log('error', 'unknown command')
        elseif success == false then
            log('error', exitOrErr)
        end

        saveHistory()
    elseif not success and inputOrErr then
        log('error', inputOrErr)
    end
end

saveHistory()

os.sleep(0.2)

FOOTER.setBackgroundColour(TERM.getBackgroundColor())
FOOTER.setTextColour(TERM.getTextColor())

TERM.scroll(1)
TERM.setCursorPos(1, TERM_H)
print()
