//*****************************************************************************
//** 1784. Check if Binary String Has at Most One Segment of Ones   leetcode **
//*****************************************************************************
//** 
//*****************************************************************************

bool checkOnesSegment(char* s) {
    int ones = 0;
    int len = strlen(s);
    int i = 0;
    while(i <= len && s[i] == 49)
    {
//        printf("%d\n",s[i]);
        i++;
    }
    for(int j = i; j < len; j++)
    {
        if(s[j] == 49) return false;
    }
    return true;
}