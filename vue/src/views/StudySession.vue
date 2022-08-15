<template>
  <div>
      <p>Question: {{currentCard+1}}</p>
      <p>{{$store.state.DeckOfCards[currentCard].question}}</p>
      <button v-on:click="previousCard()">Previous</button>
      <button v-on:click="nextCard()">Next</button>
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
        },
        previousCard() {
            if(this.currentCard > 0){
                this.currentCard--;
            }
        }
    }
}
</script>

<style>

</style>