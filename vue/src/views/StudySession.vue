<template>
  <div>
      <p>Question: {{currentCard+1}} of {{$store.state.DeckOfCards.length}}</p>
      <p>{{$store.state.DeckOfCards[currentCard].question}}</p>
      <button v-on:click="markCorrect()">Correct</button>
      <button v-on:click="markIncorrect()">Incorrect</button>

      <button v-on:click="completeSession()">Complete Session</button>
  </div>
</template>

<script>
export default {
    data(){
        return{
            currentCard: 0,
        };
    },
    methods: {
        nextCard() {
            if(this.currentCard < this.$store.state.DeckOfCards.length - 1){
                this.currentCard++;
            }
            else {
                this.$router.push({name: 'result'});
            }
        },
        completeSession(){
            this.$router.push({name: 'result'})
        },
        markCorrect(){
            this.$store.commit("QUESTION_ANSWERED", true);
            this.nextCard();
        },
        markIncorrect(){
            this.$store.commit("QUESTION_ANSWERED", false);
            this.nextCard();
        },
    }
}
</script>

<style>

</style>